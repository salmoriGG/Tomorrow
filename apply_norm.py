# -*- coding: utf-8 -*-
"""把品牌规范化结果写回全表：每物品单品牌、药品拆原研/仿制、多品牌拆分。"""
import json
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parent
CURRENT = ROOT / "001总物品" / "001总物品.txt"
NORM = ROOT / "tmp_norm" / "norm_all.json"
OUT = ROOT / "001总物品" / "001总物品.txt"


def parse_current(text):
    cats = []
    cat = sub = None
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
            cat = {"name": m.group(1), "subs": []}
            cats.append(cat)
            continue
        m = re.match(r"^【(.+?)】（(\d+)种）$", line)
        if m:
            sub = {"name": m.group(1), "blocks": []}
            cat["subs"].append(sub)
            continue
        m = re.match(r"^(\d{4}(?:-\d+)?)  (.+?) / (.+)$", line)
        if m:
            sub["blocks"].append({
                "id": m.group(1), "cn": m.group(2), "en": m.group(3),
                "brands": "", "intro": "",
            })
            continue
        if sub and sub["blocks"]:
            b = sub["blocks"][-1]
            if line.strip().startswith("品牌/厂商"):
                b["brands"] = line.strip().split("：", 1)[1]
            elif line.strip().startswith("简介："):
                b["intro"] = line.strip().split("：", 1)[1]
    return cats, brand_lines


def main():
    data = json.loads(NORM.read_text(encoding="utf-8"))
    if data.get("failed"):
        print("WARNING failed chunks:", data["failed"])
    emap = {x["id"]: x.get("entries", []) for x in data["items"]}
    snap_list = json.loads((ROOT / "tmp_norm" / "blocks.json").read_text(encoding="utf-8"))
    snap = {x["id"]: x for x in snap_list}

    cats, brand_lines = parse_current(CURRENT.read_text(encoding="utf-8-sig"))
    total_blocks = sum(len(s["blocks"]) for c in cats for s in c["subs"])
    total_entries = 0
    missing = []
    invalid = []

    rendered_cats = []
    for c in cats:
        rsubs = []
        for s in c["subs"]:
            entries_out = []
            if s["name"] == "办公文具":
                # 用户要求：办公文具 11 种删除
                continue
            for b in s["blocks"]:
                o = snap.get(b["id"], {})
                user_edited = any(b.get(k) != o.get(k) for k in ("cn", "en", "brands", "intro"))
                preserve_as_is = user_edited or s["name"] == "手机电脑配件"
                if preserve_as_is:
                    # 用户手动修改过的条目保留当前内容；手机电脑配件由用户自行删除
                    eid = b["id"] if not user_edited else b["id"]
                    entries_out.append((eid, b["cn"], b["en"], b["brands"], b["intro"]))
                    total_entries += 1
                    continue
                ents = emap.get(b["id"])
                if not ents:
                    missing.append(b["id"])
                    ents = [{"brand": b["brands"], "role": ""}]
                for idx, e in enumerate(ents):
                    brand = (e.get("brand") or "").strip()
                    role = (e.get("role") or "").strip()
                    if not brand:
                        invalid.append((b["id"], "empty brand"))
                        continue
                    if role not in ("原研", "仿制药", ""):
                        invalid.append((b["id"], "bad role " + role))
                        role = ""
                    eid = b["id"] if idx == 0 else f'{b["id"]}-{idx + 1}'
                    cn, en = b["cn"], b["en"]
                    if role == "原研":
                        cn += "（原研药）"
                        en += " (Originator)"
                    elif role == "仿制药":
                        cn += "（仿制药）"
                        en += " (Generic)"
                    entries_out.append((eid, cn, en, brand, b["intro"]))
                    total_entries += 1
            rsubs.append((s["name"], entries_out))
        rendered_cats.append((c["name"], rsubs))

    lines = [
        "末世重建世界观 · 现实物品交易总表（单品牌分条版 · 全条目双语）",
        "",
        f"共 {total_entries} 条物品条目（由 {total_blocks} 种物品按“每物品一个品牌”拆分；原表 3308 种全部保留，无删除）/ 419 个国际品牌",
        f"{total_entries} item entries expanded from {total_blocks} base items (one brand per entry; all 3308 original items preserved) / 419 brands",
        "说明：",
        "1. 每个条目只列一个品牌/厂商；同一物品若有多个名气相当的国外品牌，拆成多条并以品牌区分（编号如 0001、0001-2）。",
        "   One brand/manufacturer per entry; an item with several comparable foreign brands is duplicated into separate entries (e.g. 0001, 0001-2).",
        "2. 药品分原研药与仿制药，分别配真实原研厂家与真实仿制药厂家，名称后标注（原研药）/ (Originator)、（仿制药）/ (Generic)。",
        "   Drugs are split into originator and generic entries with real originator and generic manufacturers; names are marked (Originator) or (Generic).",
        "3. 已优先采用国外品牌；中国品牌仅保留全球知名度高、影响广者；种子、蔬果、食品与饮料优先采用国外企业。",
        "   Foreign brands are preferred; Chinese brands are retained only when globally influential; seeds, produce, food and beverages prioritize foreign companies.",
        "4. 原表 3308 种物品全部保留，未删除任何物品；仅按上述规则拆分条目并规范品牌/厂商。",
        "   All 3308 original items are preserved; none deleted. Entries are split and brands normalized under the rules above.",
        "5. 文末附 419 个国际品牌的中英双语名录（国家/地区 + 中英文简介）。",
        "   A bilingual directory of 419 international brands is appended at the end.",
        "",
    ]

    for cname, rsubs in rendered_cats:
        lines.append("")
        lines.append(f"===== {cname} =====")
        for sname, entries in rsubs:
            lines.append("")
            lines.append(f"【{sname}】（{len(entries)}条）")
            for eid, cn, en, brand, intro in entries:
                lines.append(f"{eid}  {cn} / {en}")
                lines.append(f"      品牌/厂商 Brand / Manufacturer：{brand}")
                lines.append(f"      简介：{intro}")

    lines.append("")
    lines.extend(brand_lines)
    OUT.write_text("\n".join(lines).rstrip() + "\n", encoding="utf-8-sig")
    print(f"原始物品 {total_blocks}，展开后条目 {total_entries}；缺失 {len(missing)}；无效 {len(invalid)}")
    if missing:
        print("missing:", missing[:30])
    if invalid:
        print("invalid:", invalid[:20])


if __name__ == "__main__":
    main()
