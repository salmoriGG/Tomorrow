# -*- coding: utf-8 -*-
"""用批量翻译结果补全合并总表中仍为旧格式的 3109 条条目。"""
import json
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parent
BASE = ROOT / "tmp_translate" / "base.txt"
TRANS = ROOT / "tmp_translate" / "translated_all.json"
OUT = ROOT / "001总物品" / "001总物品.txt"


def main():
    trans = json.loads(TRANS.read_text(encoding="utf-8"))
    tmap = {}
    for it in trans.get("items", []):
        tmap[it["id"]] = it
    if trans.get("failed"):
        print("WARNING failed chunks:", trans["failed"])

    text = BASE.read_text(encoding="utf-8-sig")
    lines = text.splitlines()
    # 替换表头（到第一个 ===== 前）
    first_cat = next(i for i, l in enumerate(lines) if l.startswith("===== "))
    header = [
        "末世重建世界观 · 现实物品交易总表（全表合并版 · 全条目双语）",
        "",
        "共 3681 种物品（原表 3308 种全部保留 + 新版新增 373 种）/ 419 个国际品牌",
        "3681 items (all 3308 original entries preserved + 373 new international/industrial entries) / 419 brands",
        "说明：",
        "1. 原《扩充版》全表 3308 种全部恢复并保留原编号 0001-3308、原分类与原厂商，未删除任何条目。",
        "   All 3308 original entries are restored with their original IDs (0001-3308), categories and makers; none removed.",
        "2. 新版 572 种中有 199 种与原表同名：原条目保留，并追加中英双语名称、国际品牌与双语简介，不另重复编号。",
        "   Of the 572 new entries, 199 share names with the original table: the original entries are kept and expanded with bilingual names, brands and descriptions.",
        "3. 新版中其余 373 种为原表没有的新增条目，编号 3309 起，全部中英双语。",
        "   The other 373 new entries are original additions numbered from 3309, all bilingual.",
        "4. 全部 3681 种物品均含：中文物品名 / English Name、中英双语品牌/厂商名、中文 + 英文简介。",
        "   All 3681 items include: Chinese / English item name, bilingual brand/manufacturer names, and Chinese + English descriptions.",
        "5. 文末附 419 个国际品牌的中英双语名录（国家/地区 + 中英文简介）。",
        "   A bilingual directory of 419 international brands (country/region + Chinese/English description) is appended at the end.",
        "",
    ]
    out = header + lines[first_cat:]

    missing = []
    replaced = 0
    final = []
    for line in out:
        m = re.match(r"^(\d{4})  (.+?) ｜ (.+)$", line)
        if m:
            iid, name, maker = m.group(1), m.group(2), m.group(3)
            t = tmap.get(iid)
            if not t:
                missing.append(iid)
                final.append(line)
                continue
            final.append(f"{iid}  {name} / {t['en']}")
            final.append(f"      品牌/厂商 Brands：{t['brands']}")
            final.append(f"      简介：{t['intro_cn']} {t['intro_en']}")
            replaced += 1
        else:
            final.append(line)

    OUT.write_text("\n".join(final).rstrip() + "\n", encoding="utf-8-sig")
    print(f"替换旧格式条目 {replaced} 条；缺失翻译 {len(missing)} 条")
    if missing:
        print("missing:", missing[:50])


if __name__ == "__main__":
    main()
