# -*- coding: utf-8 -*-
"""将原 3308 种全表与新版 572 种双语国际品牌表合并为单个 TXT，不删除原条目。"""
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parent
V1 = ROOT / "_tmp_v1_3308.txt"
V2 = ROOT / "_tmp_v2_572.txt"
OUT = ROOT / "001总物品" / "001总物品.txt"

RE_CAT = re.compile(r"^===== (.+?) =====$")
RE_SUB = re.compile(r"^【(.+?)】（(\d+)种）$")


def parse_v1(text):
    cats = []
    cat = sub = None
    for line in text.splitlines():
        m = RE_CAT.match(line)
        if m:
            cat = (m.group(1), [])
            cats.append(cat)
            continue
        m = RE_SUB.match(line)
        if m:
            sub = (m.group(1), [])
            cat[1].append(sub)
            continue
        m = re.match(r"^(\d{4})  (.+?) ｜ (.+)$", line)
        if m and sub is not None:
            sub[1].append({"id": m.group(1), "name": m.group(2), "maker": m.group(3)})
    return cats


def parse_v2(text):
    cats = []
    cat = sub = None
    cur = None
    brand_lines = []
    in_brand = False
    for line in text.splitlines():
        if line.startswith("===== 品牌名录"):
            in_brand = True
            brand_lines.append(line)
            continue
        if in_brand:
            brand_lines.append(line)
            continue
        m = re.match(r"^===== (.+?) =====$", line)
        if m:
            cat = (m.group(1), [])
            cats.append(cat)
            continue
        m = RE_SUB.match(line)
        if m:
            sub = (m.group(1), [])
            cat[1].append(sub)
            cur = None
            continue
        m = re.match(r"^(\d{4})  (.+?) / (.+)$", line)
        if m and sub is not None:
            cur = {"cn": m.group(2), "en": m.group(3), "brands": "", "intro": ""}
            sub[1].append(cur)
            continue
        if cur is not None and line.strip().startswith("品牌/厂商 Brands："):
            cur["brands"] = line.strip().split("：", 1)[1]
            continue
        if cur is not None and line.strip().startswith("简介："):
            cur["intro"] = line.strip().split("：", 1)[1]
            continue
    return cats, brand_lines


def main():
    v1_text = V1.read_text(encoding="utf-8-sig")
    v2_text = V2.read_text(encoding="utf-8-sig")
    v1 = parse_v1(v1_text)
    v2, brand_lines = parse_v2(v2_text)

    v2map = {}
    for cat, subs in v2:
        for sub, items in subs:
            for it in items:
                v2map[it["cn"]] = it

    old_names = {it["name"] for _, subs in v1 for _, items in subs for it in items}
    old_count = len(old_names)
    upgraded = sum(1 for n in old_names if n in v2map)
    new_items = []
    for cat, subs in v2:
        for sub, items in subs:
            for it in items:
                if it["cn"] not in old_names:
                    new_items.append((cat, sub, it))

    new_count = len(new_items)
    new_ids = {}
    nid = old_count + 1
    # 保持新版分类/子类顺序
    new_cats = []
    for cat, subs in v2:
        nc = (cat, [])
        for sub, items in subs:
            ns = (sub, [])
            for it in items:
                if it["cn"] not in old_names:
                    ns[1].append(it)
            if ns[1]:
                nc[1].append(ns)
        if nc[1]:
            new_cats.append(nc)

    lines = [
        "末世重建世界观 · 现实物品交易总表（全表合并版）",
        "",
        f"共 {old_count + new_count} 种物品（原表 {old_count} 种全部保留 + 新版新增 {new_count} 种）/ 419 个国际品牌",
        "说明：",
        f"1. 原《扩充版》全表 {old_count} 种全部恢复并保留原编号 0001-3308、原分类与原厂商，未删除任何条目。",
        f"2. 新版 572 种中有 {upgraded} 种与原表同名：原条目保留，并追加中英双语名称、国际品牌与双语简介，不另重复编号。",
        f"3. 新版中其余 {new_count} 种为原表没有的新增条目，编号 3309 起，全部中英双语。",
        "4. 文末附 419 个国际品牌的中英双语名录（国家/地区 + 中英文简介）。",
        "5. 原表条目保持原格式，便于与旧版本、旧存档或旧脚本对照；新增/重名升级条目为三行双语格式。",
        "",
    ]

    # 原表
    for cat, subs in v1:
        lines.append("")
        lines.append(f"===== {cat} =====")
        for sub, items in subs:
            lines.append("")
            lines.append(f"【{sub}】（{len(items)}种）")
            for it in items:
                hit = v2map.get(it["name"])
                if hit:
                    lines.append(f"{it['id']}  {it['name']} / {hit['en']}")
                    lines.append(f"      品牌/厂商 Brands：原表 {it['maker']}；新版 {hit['brands']}")
                    lines.append(f"      简介：{hit['intro']}")
                else:
                    lines.append(f"{it['id']}  {it['name']} ｜ {it['maker']}")

    # 新增（新版独有）
    for cat, subs in new_cats:
        lines.append("")
        lines.append(f"===== 新增｜{cat} =====")
        for sub, items in subs:
            lines.append("")
            lines.append(f"【{sub}】（{len(items)}种）")
            for it in items:
                lines.append(f"{nid:04d}  {it['cn']} / {it['en']}")
                lines.append(f"      品牌/厂商 Brands：{it['brands']}")
                lines.append(f"      简介：{it['intro']}")
                nid += 1

    # 品牌名录
    lines.append("")
    lines.extend(brand_lines)
    OUT.write_text("\n".join(lines).rstrip() + "\n", encoding="utf-8-sig")
    print(f"原表 {old_count} 种，重名升级 {upgraded} 种，新增 {new_count} 种，总 {old_count + new_count} 种")


if __name__ == "__main__":
    main()
