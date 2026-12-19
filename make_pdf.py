"""Tạo 72-noi-thong-kho-thiet-ke.pdf từ CLAUDE.md (bỏ phần "Ghi chú cho Claude") và 72-con-quy.md."""
import re
import sys
from pathlib import Path

from reportlab.lib.colors import HexColor
from reportlab.lib.enums import TA_LEFT
from reportlab.lib.pagesizes import A4
from reportlab.lib.styles import ParagraphStyle
from reportlab.lib.units import mm
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.platypus import (CondPageBreak, Image, ListFlowable, ListItem, PageBreak, Paragraph, SimpleDocTemplate,
                                Spacer, Table, TableStyle)

HERE = Path(__file__).parent
SRC = HERE / "CLAUDE.md"
DEMONS = HERE / "72-con-quy.md"
OUT = HERE / "72-noi-thong-kho-thiet-ke.pdf"
FONTS = "/usr/share/fonts/truetype/noto/"

pdfmetrics.registerFont(TTFont("Sans", FONTS + "NotoSans-Regular.ttf"))
pdfmetrics.registerFont(TTFont("Sans-B", FONTS + "NotoSans-Bold.ttf"))
pdfmetrics.registerFont(TTFont("Sans-I", FONTS + "NotoSans-Italic.ttf"))
pdfmetrics.registerFont(TTFont("Serif-B", FONTS + "NotoSerif-Bold.ttf"))
pdfmetrics.registerFont(TTFont("Sym", "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"))  # Noto Sans thiếu ★
pdfmetrics.registerFontFamily("Sans", normal="Sans", bold="Sans-B", italic="Sans-I", boldItalic="Sans-B")

INK = HexColor("#1b1512")
BLOOD = HexColor("#8a1c1c")
GOLD = HexColor("#a07a2c")
NIGHT = HexColor("#120d0c")

body = ParagraphStyle("body", fontName="Sans", fontSize=10.5, leading=15.5, textColor=INK, spaceAfter=6, alignment=TA_LEFT)
h1 = ParagraphStyle("h1", fontName="Serif-B", fontSize=24, leading=28, rightIndent=42 * mm, textColor=HexColor("#f3e6c8"))
sub = ParagraphStyle("sub", parent=body, rightIndent=42 * mm, fontName="Sans-I", textColor=HexColor("#cbb98f"), fontSize=10.5)
h2 = ParagraphStyle("h2", fontName="Serif-B", fontSize=15, leading=19, textColor=BLOOD, spaceBefore=14, spaceAfter=6, keepWithNext=1)
h3 = ParagraphStyle("h3", fontName="Sans-B", fontSize=12, leading=16, textColor=INK, spaceBefore=8, spaceAfter=3, keepWithNext=1)
item = ParagraphStyle("item", parent=body, spaceAfter=3)
h1b = ParagraphStyle("h1b", fontName="Serif-B", fontSize=22, leading=26, textColor=BLOOD, spaceAfter=8)
cell = ParagraphStyle("cell", fontName="Sans", fontSize=8.5, leading=11, textColor=INK)
head = ParagraphStyle("head", parent=cell, fontName="Sans-B", textColor=HexColor("#f3e6c8"))


def inline(text: str) -> str:
    text = text.replace("&", "&amp;").replace("<", "&lt;").replace(">", "&gt;")
    text = re.sub(r"\*\*(.+?)\*\*", r"<b>\1</b>", text)
    text = re.sub(r"`(.+?)`", r"\1", text)
    text = text.replace("★", '<font name="Sym" color="#a07a2c">★</font>')
    return text


def parse(md: str):
    title, intro, blocks = "", [], []
    lines = md.split("\n")
    i = 0
    lst = None  # (kind, items)

    def flush():
        nonlocal lst
        if lst:
            blocks.append(("list",) + lst)
            lst = None

    while i < len(lines):
        line = lines[i].rstrip()
        i += 1
        if line.startswith("### "):
            flush()
            blocks.append(("h3", line[4:].strip()))
        elif line.startswith("## "):
            flush()
            if line[3:].strip() == "Ghi chú cho Claude":
                break
            blocks.append(("h2", line[3:].strip()))
        elif line.startswith("# "):
            title = line[2:].strip()
        elif m := re.match(r"^!\[(.*?)\]\((.+?)\)$", line):
            flush()
            if blocks and blocks[-1][0] == "imgs":
                blocks[-1][1].append((m.group(1), m.group(2)))
            else:
                blocks.append(("imgs", [(m.group(1), m.group(2))]))
        elif line.startswith("|"):
            flush()
            rows = []
            while line.startswith("|"):
                cells = [c.strip() for c in line.strip("|").split("|")]
                if not all(re.fullmatch(r":?-+:?", c) for c in cells):
                    rows.append(cells)
                if i >= len(lines):
                    break
                line = lines[i].rstrip()
                i += 1
            blocks.append(("table", rows))
            if not line.startswith("|"):
                i -= 1
        elif m := re.match(r"^(-|\d+\.)\s+(.*)", line):
            kind = "ol" if m.group(1)[0].isdigit() else "ul"
            if not lst or lst[0] != kind:
                flush()
                lst = (kind, [])
            lst[1].append(m.group(2))
        elif not line:
            flush()
        else:
            flush()
            (intro if not blocks else blocks).append(("p", line) if blocks else line)
    flush()
    return title, intro, blocks


def cover(canvas, doc):
    w, h = A4
    canvas.saveState()
    canvas.setFillColor(NIGHT)
    canvas.rect(0, h - 78 * mm, w, 78 * mm, fill=1, stroke=0)
    canvas.setStrokeColor(GOLD)
    canvas.setLineWidth(1.2)
    canvas.line(18 * mm, h - 78 * mm + 6 * mm, w - 18 * mm, h - 78 * mm + 6 * mm)
    # Ngôi sao sáu cánh: con dấu Solomon
    cx, cy, r = w - 38 * mm, h - 36 * mm, 17 * mm
    import math
    for start in (90, 270):
        pts = [(cx + r * math.cos(math.radians(start + k * 120)), cy + r * math.sin(math.radians(start + k * 120))) for k in range(3)]
        p = canvas.beginPath()
        p.moveTo(*pts[0])
        for pt in pts[1:]:
            p.lineTo(*pt)
        p.close()
        canvas.drawPath(p, stroke=1, fill=0)
    canvas.circle(cx, cy, r * 1.12, stroke=1, fill=0)
    footer(canvas, doc)
    canvas.restoreState()


def footer(canvas, doc):
    canvas.saveState()
    canvas.setFont("Sans", 8.5)
    canvas.setFillColor(HexColor("#7a6e66"))
    canvas.drawString(18 * mm, 12 * mm, "72 Nỗi Thống Khổ · The 72 Torments · thiết kế (bản nháp)")
    canvas.drawRightString(A4[0] - 18 * mm, 12 * mm, str(doc.page))
    canvas.restoreState()


def render(blocks):
    story = []
    for b in blocks:
        if b[0] == "imgs":
            story.append(images(b[1], 62 * mm if len(b[1]) > 1 else 115 * mm))
            story.append(Spacer(1, 6))
            continue
        if b[0] == "table":
            story.append(table(b[1]))
            story.append(Spacer(1, 6))
            continue
        if b[0] == "h2":
            story.append(CondPageBreak(35 * mm))
            story.append(Paragraph(inline(b[1]), h2))
        elif b[0] == "h3":
            story.append(CondPageBreak(30 * mm))
            story.append(Paragraph(inline(b[1]), h3))
        elif b[0] == "p":
            story.append(Paragraph(inline(b[1]), body))
        else:
            kind, items = b[1], b[2]
            story.append(ListFlowable(
                [ListItem(Paragraph(inline(t), item), leftIndent=14) for t in items],
                bulletType="1" if kind == "ol" else "bullet",
                start=1 if kind == "ol" else "•",
                bulletFontName="Sans-B" if kind == "ol" else "Sans",
                bulletFontSize=10, bulletColor=BLOOD, leftIndent=14,
            ))
            story.append(Spacer(1, 4))
    return story


def images(items, height=62 * mm):
    usable = A4[0] - 36 * mm
    pics, caps, widths = [], [], []
    for cap, path in items:
        img = Image(str(HERE / path))
        w = img.imageWidth * height / img.imageHeight
        img.drawWidth, img.drawHeight = w, height
        pics.append(img)
        caps.append(Paragraph(inline(cap), ParagraphStyle("cap", parent=cell, fontName="Sans-I", textColor=HexColor("#6b5f57"))))
        widths.append(w + 6)
    scale = min(1, usable / sum(widths))
    for img in pics:
        img.drawWidth *= scale; img.drawHeight *= scale
    t = Table([pics, caps], colWidths=[w * scale for w in widths], hAlign="LEFT")
    t.setStyle(TableStyle([("VALIGN", (0, 0), (-1, -1), "TOP"), ("LEFTPADDING", (0, 0), (-1, -1), 0)]))
    return t


def table(rows):
    widths = [13 * mm, 34 * mm, 20 * mm, 30 * mm, None]
    usable = A4[0] - 36 * mm
    widths[-1] = usable - sum(w for w in widths[:-1])
    data = [[Paragraph(inline(c), head if r == 0 else cell) for c in row] for r, row in enumerate(rows)]
    t = Table(data, colWidths=widths, repeatRows=1)
    style = [
        ("BACKGROUND", (0, 0), (-1, 0), NIGHT),
        ("VALIGN", (0, 0), (-1, -1), "TOP"),
        ("TOPPADDING", (0, 0), (-1, -1), 3), ("BOTTOMPADDING", (0, 0), (-1, -1), 3),
        ("LINEBELOW", (0, 0), (-1, -1), 0.3, HexColor("#d9cfc4")),
    ]
    for r in range(2, len(data), 2):
        style.append(("BACKGROUND", (0, r), (-1, r), HexColor("#f6f1ea")))
    t.setStyle(TableStyle(style))
    return t


def build():
    title, intro, blocks = parse(SRC.read_text(encoding="utf-8"))
    story = [Spacer(1, 2 * mm), Paragraph(inline(title), h1), Spacer(1, 4 * mm)]
    story += [Paragraph(inline(t), sub) for t in intro]
    story.append(Spacer(1, 26 * mm))
    story += render(blocks)
    t2, intro2, blocks2 = parse(DEMONS.read_text(encoding="utf-8"))
    story += [PageBreak(), Paragraph(inline(t2), h1b)]
    story += [Paragraph(inline(t), body) for t in intro2]
    story += render(blocks2)
    doc = SimpleDocTemplate(str(OUT), pagesize=A4, leftMargin=18 * mm, rightMargin=18 * mm,
                            topMargin=16 * mm, bottomMargin=20 * mm,
                            title=title, author="72 Nỗi Thống Khổ")
    doc.build(story, onFirstPage=cover, onLaterPages=footer)
    print(OUT)


if __name__ == "__main__":
    sys.exit(build())
