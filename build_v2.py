# -*- coding: utf-8 -*-
"""构建中英双语、国际化品牌取向的《001总物品》单文件。"""
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parent
SRC = ROOT / "src"
OUT_DIR = ROOT / "001总物品"
OUT_TXT = OUT_DIR / "001总物品.txt"


def parse_brands():
    brands = {}
    groups = []
    for p in sorted(SRC.glob("v2_brands_*.txt")):
        group = None
        for ln, raw in enumerate(p.read_text(encoding="utf-8-sig").splitlines(), 1):
            line = raw.strip()
            if not line:
                continue
            if line.startswith("# "):
                group = line[2:].strip().replace("品牌名录数据：", "")
                groups.append((group, []))
                continue
            parts = [x.strip() for x in line.split("|")]
            if len(parts) != 5:
                raise SystemExit(f"{p.name}:{ln} 字段数应为5: {line}")
            cn, en, country, intro_cn, intro_en = parts
            if cn in brands:
                raise SystemExit(f"{p.name}:{ln} 重复品牌: {cn}")
            brands[cn] = {
                "cn": cn, "en": en, "country": country,
                "intro_cn": intro_cn, "intro_en": intro_en,
            }
            if not groups:
                groups.append(("品牌 Brand", []))
            groups[-1][1].append(cn)
    return brands, groups


def parse_items():
    cats = []
    for p in sorted(SRC.glob("v2_items_*.txt")):
        cat = None
        for ln, raw in enumerate(p.read_text(encoding="utf-8-sig").splitlines(), 1):
            line = raw.strip()
            if not line:
                continue
            if line.startswith("## "):
                if cat is None:
                    raise SystemExit(f"{p.name}:{ln} 子类不在大类下")
                cat[1].append((line[3:].strip(), []))
            elif line.startswith("# "):
                cat = (line[2:].strip(), [])
                cats.append(cat)
            else:
                if cat is None or not cat[1]:
                    raise SystemExit(f"{p.name}:{ln} 条目不在子类下: {line}")
                parts = [x.strip() for x in line.split("|")]
                if len(parts) != 5:
                    raise SystemExit(f"{p.name}:{ln} 字段数应为5: {line}")
                cat[1][-1][1].append(parts)
    return cats


CAT_ALIAS = {
    "汽车与交通（补充）": "航空航天与交通",
    "汽车与出行科技": "航空航天与交通",
    "消费与奢侈品牌（补充）": "消费与奢侈品牌",
    "医药与医疗（补充）": "医疗与生物科技",
    "医药与医疗耗材": "医疗与生物科技",
    "航空航天与防务（补充）": "航空航天与交通",
    "工业材料（补充）": "工业材料",
    "焊接与工业连接": "工业耗材与防护",
    "传动与流体设备（补充）": "工业装备",
    "环保与公用工程": "工业装备",
    "电池与半导体制造": "电子与半导体",
    "石油化工与矿业原料": "石化与矿业原料",
}


def merge_categories(cats):
    merged = []
    index = {}
    for cat, subs in cats:
        cat = CAT_ALIAS.get(cat, cat)
        if cat not in index:
            index[cat] = (cat, [])
            merged.append(index[cat])
        target = index[cat][1]
        for sub, items in subs:
            sub = re.sub(r"（补充）$", "", sub)
            found = next((s for s in target if s[0] == sub), None)
            if found:
                found[1].extend(items)
            else:
                target.append((sub, items))
    return merged


def main():
    brands, brand_groups = parse_brands()
    cats = merge_categories(parse_items())

    errors = []
    for cat, subs in cats:
        for sub, items in subs:
            for cn, en, brand_str, icn, ien in items:
                for token in [t.strip() for t in brand_str.split("、") if t.strip()]:
                    if not any(token == b or token.startswith(b + " ") for b in brands):
                        errors.append(f"品牌未收录: {token}（条目：{cn}）")
    if errors:
        print("\n".join(errors[:100]))
        print(f"共 {len(errors)} 个品牌校验问题")
        raise SystemExit(1)

    total = sum(len(items) for _, subs in cats for _, items in subs)

    lines = [
        "末世重建世界观 · 现实物品与工业品牌总表（中英双语）",
        f"Reality-based Items and Industrial Brands for Post-Calamity Reconstruction (Bilingual)",
        "",
        f"共 {total} 种物品 / {len(brands)} 个品牌（不含武器、弹药、武器配件与护甲）",
        f"{total} items / {len(brands)} brands (excluding weapons, ammunition, weapon accessories and armor)",
        "",
        "说明：本表以国际品牌、工业产品及工业制造用途物品为主，已删去大部分影响力中等或偏小的国产品牌；",
        "每条包含物品中英文名称、品牌/厂商、以及简洁的中英文物品简介；文末附中英文品牌介绍。",
        "Note: This edition focuses on international brands, industrial products and manufacturing inputs; most small and mid-tier domestic Chinese brands were removed.",
        "Each entry gives the item name in Chinese and English, brands/manufacturers, and a concise bilingual description. A bilingual brand directory follows at the end.",
        "",
    ]

    CAT_EN = {
        "工业材料": "Industrial Materials",
        "工业装备": "Industrial Equipment",
        "工业零部件与自动化": "Industrial Components and Automation",
        "过程装备与制造": "Process Equipment and Manufacturing",
        "工业耗材与防护": "Industrial Consumables and Protection",
        "电子与半导体": "Electronics and Semiconductors",
        "能源与电力": "Energy and Power",
        "航空航天与交通": "Aerospace and Transportation",
        "医疗与生物科技": "Medical and Biotechnology",
        "消费与奢侈品牌": "Consumer and Luxury Brands",
        "石化与矿业原料": "Petrochemicals and Mining Feedstock",
        "国际品牌消费品": "International Consumer Brands",
    }
    nid = 1
    for cat, subs in cats:
        lines.append("")
        lines.append(f"===== {cat} / {CAT_EN.get(cat, cat)} =====")
        for sub, items in subs:
            lines.append("")
            lines.append(f"【{sub}】（{len(items)}种）")
            for cn, en, brand_str, icn, ien in items:
                lines.append(f"{nid:04d}  {cn} / {en}")
                lines.append(f"      品牌/厂商 Brands：{brand_str}")
                lines.append(f"      简介：{icn} {ien}")
                nid += 1

    lines.append("")
    lines.append("===== 品牌名录 / Brand Directory =====")
    bid = 1
    for group, names in brand_groups:
        if not names:
            continue
        lines.append("")
        lines.append(f"【{group}】（{len(names)}个）")
        for cn in names:
            b = brands[cn]
            lines.append(f"B{bid:03d}  {b['cn']} / {b['en']} ｜ {b['country']}")
            lines.append(f"      简介：{b['intro_cn']} {b['intro_en']}")
            bid += 1

    OUT_DIR.mkdir(exist_ok=True)
    OUT_TXT.write_text("\n".join(lines) + "\n", encoding="utf-8-sig")
    print(f"OK 物品 {total} 种，品牌 {len(brands)} 个")
    print(OUT_TXT)


if __name__ == "__main__":
    main()
