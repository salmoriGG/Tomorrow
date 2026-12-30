# -*- coding: utf-8 -*-
"""合并原始物品表 + 厂商映射 + 新增品类，输出全品类厂商版 TXT/CSV。"""
import csv
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent
SRC = ROOT / "src"
ORIG = ROOT / "现实物品交易表_扩充版.txt"

ITEM_RE = re.compile(r"^(\d{4})\s{2}(.+?)\s*$")
CAT_RE = re.compile(r"^=====\s*(.+?)\s*=====\s*$")
SUB_RE = re.compile(r"^【(.+?)】（(\d+)种）\s*$")


def parse_original():
    cats = []  # [(cat, [(sub, [ (id,name) ])])]
    cat = sub = None
    for line in ORIG.read_text(encoding="utf-8-sig").splitlines():
        m = CAT_RE.match(line)
        if m:
            cat = (m.group(1), [])
            cats.append(cat)
            continue
        m = SUB_RE.match(line)
        if m:
            sub = (m.group(1), [])
            cat[1].append(sub)
            continue
        m = ITEM_RE.match(line)
        if m:
            sub[1].append((m.group(1), m.group(2)))
    return cats


def parse_mapping():
    mapping = {}
    for p in sorted(SRC.glob("map_*.txt")):
        for ln, raw in enumerate(p.read_text(encoding="utf-8-sig").splitlines(), 1):
            line = raw.strip()
            if not line or line.startswith("#"):
                continue
            if "|" not in line:
                raise SystemExit(f"{p.name}:{ln} 缺少 | : {line}")
            k, v = line.split("|", 1)
            k, v = k.strip(), v.strip()
            if k in mapping:
                raise SystemExit(f"{p.name}:{ln} 重复编号 {k}")
            mapping[k] = v
    return mapping


def parse_new():
    cats = []
    for p in sorted(SRC.glob("new_*.txt")):
        cat = None
        for ln, raw in enumerate(p.read_text(encoding="utf-8-sig").splitlines(), 1):
            line = raw.strip()
            if not line:
                continue
            if line.startswith("## "):
                if cat is None:
                    raise SystemExit(f"{p.name}:{ln} 子类出现在大类之前")
                cat[1].append((line[3:].strip(), []))
            elif line.startswith("# "):
                cat = (line[2:].strip(), [])
                cats.append(cat)
            else:
                if cat is None or not cat[1]:
                    raise SystemExit(f"{p.name}:{ln} 条目不在子类下: {line}")
                if "|" not in line:
                    raise SystemExit(f"{p.name}:{ln} 缺少 | : {line}")
                name, maker = line.split("|", 1)
                cat[1][-1][1].append((name.strip(), maker.strip()))
    return cats


CAT_ALIAS = {
    "家居与家具": "家居与家电",
    "家居与家用电器（补充）": "家居与家电",
    "家居日用（补充）": "家居与家电",
    "家居与厨房（补充）": "家居与家电",
    "家居与厨房（补充二）": "家居与家电",
    "食品与饮料（补充）": "食品与饮料",
    "食品与饮料（补充二）": "食品与饮料",
    "食品与保健（补充）": "食品与饮料",
    "服装鞋帽与箱包（补充）": "服装鞋帽与箱包",
    "服装鞋帽与箱包（补充二）": "服装鞋帽与箱包",
    "母婴与玩具（补充）": "母婴与玩具",
    "母婴与玩具（补充二）": "母婴与玩具",
    "宠物用品（补充二）": "宠物用品",
    "汽车摩托与配件（补充）": "汽车摩托与配件",
    "建筑材料与五金（补充）": "建筑材料与五金",
    "五金工具与电工（补充）": "建筑材料与五金",
    "运动户外（补充）": "运动健身",
    "运动户外（补充二）": "运动健身",
    "保健与家庭护理（补充）": "保健与家庭护理",
    "日化个护（补充）": "日化与个护",
    "日化美妆（补充二）": "日化与个护",
    "数码与办公（补充）": "办公与文具",
    "食品与饮料（补充三）": "食品与饮料",
    "日化与个护（补充三）": "日化与个护",
    "园艺与户外露营（补充）": "园艺与户外露营",
    "应急与防护（补充）": "应急与防护",
    "宠物用品（补充）": "宠物用品",
    "图书与音像（补充）": "图书与音像",
    "母婴与玩具（补充三）": "母婴与玩具",
    "建筑材料与五金（补充三）": "建筑材料与五金",
    "园艺与户外露营（补充二）": "园艺与户外露营",
    "航空航天材料（补充）": "航空航天材料",
    "新能源与储能（补充）": "新能源与储能",
    "机器人与智能装备（补充）": "机器人与智能装备",
    "量子与先进计算（补充）": "量子与先进计算",
    "深海与极地装备（补充）": "深海与极地装备",
}

def norm_cat(name):
    return CAT_ALIAS.get(name, name)

def main():
    orig = parse_original()
    mapping = parse_mapping()
    new = parse_new()

    errors = []
    out_cats = []
    seen_names = {}

    for cat, subs in orig:
        osubs = []
        for sub, items in subs:
            oitems = []
            for iid, name in items:
                maker = mapping.get(iid)
                if not maker:
                    errors.append(f"缺少厂商映射: {iid} {name}")
                    maker = "【待补】"
                oitems.append((iid, name, maker))
                seen_names.setdefault(name, []).append(iid)
            osubs.append((sub, oitems))
        out_cats.append((cat, osubs))

    used = set(mapping)
    orig_ids = {i for _, s in orig for _, it in s for i, _ in it}
    extra = used - orig_ids
    if extra:
        errors.append(f"映射中有不存在的编号: {sorted(extra)[:20]}")

    nid = 1939
    cat_index = {c[0]: c for c in out_cats}
    for cat, subs in new:
        cat = norm_cat(cat)
        if cat not in cat_index:
            newcat = (cat, [])
            out_cats.append(newcat)
            cat_index[cat] = newcat
        target = cat_index[cat][1]
        for sub, items in subs:
            nitems = []
            for name, maker in items:
                iid = f"{nid:04d}"
                nitems.append((iid, name, maker))
                if name in seen_names:
                    errors.append(f"新条目重名: {name} ({iid} 与 {seen_names[name]})")
                seen_names.setdefault(name, []).append(iid)
                nid += 1
            # 合并同名子类
            found = None
            for s2 in target:
                if s2[0] == sub:
                    found = s2
                    break
            if found:
                found[1].extend(nitems)
            else:
                target.append((sub, nitems))

    # 新增条目按最终分类顺序重新连续编号（1939 起），保证输出编号递增
    nid = 1939
    for cat, subs in out_cats:
        for sub, items in subs:
            for idx, (iid, name, maker) in enumerate(items):
                if int(iid) >= 1939:
                    items[idx] = (f"{nid:04d}", name, maker)
                    nid += 1

    if errors:
        print("\n".join(errors[:200]))
        print(f"共 {len(errors)} 个问题")
        sys.exit(1)

    total = sum(len(items) for _, subs in out_cats for _, items in subs)
    lines = [
        "末世重建世界观 · 现实物品交易表（全品类 · 厂商版）",
        f"共 {total} 种（不含武器、弹药、配件与护甲）",
        "说明：编号 0001-1938 沿用原《扩充版》并逐条补充厂商；1939 起为本次新增品类。",
        "「｜」后为制造/营销商；药品含原研厂与主要仿制药企；文物、艺术品与收藏品标注作者、发行方或馆藏出处。",
    ]
    for cat, subs in out_cats:
        lines.append("")
        lines.append(f"===== {cat} =====")
        for sub, items in subs:
            lines.append("")
            lines.append(f"【{sub}】（{len(items)}种）")
            for iid, name, maker in items:
                lines.append(f"{iid}  {name} ｜ {maker}")
    out_dir = ROOT / "001总物品"
    out_dir.mkdir(exist_ok=True)
    out_txt = out_dir / "001总物品.txt"
    out_txt.write_text("\n".join(lines) + "\n", encoding="utf-8-sig")

    print(f"OK 共 {total} 种，{len(out_cats)} 个大类")
    print(out_txt)


if __name__ == "__main__":
    main()
