"""
JoyChick 95 — StarUML-Style Color-Coded Diagram Generator & Word (.docx) SRS Exporter.
Generates clean StarUML-style PNG diagrams:
  - English diagrams -> assets/diagrams/en/   (referenced by root SRS.md)
  - Vietnamese diagrams -> docs/assets/diagrams/ (referenced by docs/SRS.md)
Exports Microsoft Word (.docx) documents into docs/:
  - docs/JoyChick95_SRS_EN.docx
  - docs/JoyChick95_SRS_VI.docx
"""

import re
import shutil
from pathlib import Path

import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
import matplotlib.font_manager as fm
from matplotlib.patches import (
    Circle,
    Ellipse,
    FancyArrowPatch,
    FancyBboxPatch,
    Polygon,
    Rectangle,
)

from docx import Document
from docx.shared import Inches, Pt, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT, WD_ALIGN_VERTICAL
from docx.oxml import OxmlElement, parse_xml
from docx.oxml.ns import nsdecls, qn

ROOT = Path(__file__).resolve().parent.parent
DIAG_DIR_EN = ROOT / "assets" / "diagrams" / "en"
DIAG_DIR_VI = ROOT / "docs" / "assets" / "diagrams"
OLD_VI_DIR = ROOT / "assets" / "diagrams" / "vi"
DOCS_DIR = ROOT / "docs"


def pick_font():
    preferred = ["Segoe UI", "Arial", "Tahoma", "DejaVu Sans"]
    available = {f.name for f in fm.fontManager.ttflist}
    for name in preferred:
        if name in available:
            return name
    return "DejaVu Sans"


FONT_FAMILY = pick_font()
plt.rcParams["font.family"] = FONT_FAMILY
plt.rcParams["axes.unicode_minus"] = False

# Clean StarUML Pastel Fills + Crisp Borders (Department / Role Color-Coding)
C = {
    "bg": "#FFFFFF",
    "ink": "#1F1F1F",
    "muted": "#555555",
    "line": "#333333",
    "ctr_f": "#FDECEA", "ctr_h": "#F8D2CE", "ctr_b": "#C93B2B",   # COUNTER: Brick Red
    "din_f": "#FEF6E4", "din_h": "#FCE6B8", "din_b": "#C97B22",   # DINING: Honey Gold
    "kit_f": "#E6F4F1", "kit_h": "#C2E5DE", "kit_b": "#2D756B",   # KITCHEN: Mint Teal
    "mgr_f": "#F2F2F2", "mgr_h": "#DFDFDF", "mgr_b": "#6A5E60",   # MANAGER: Slate
    "sys_f": "#EAF2F8", "sys_h": "#CDE0F0", "sys_b": "#2F6690",   # SYSTEM/UI/ACTOR: Steel Blue
    "enum_f": "#FFF8E1", "enum_h": "#FFECB3", "enum_b": "#B7791F", # ENUM: Warm Amber
    "ok_f": "#EAF7EE", "ok_h": "#C8E6C9", "ok_b": "#2E7D32",       # SUCCESS/READY: Green
    "err_f": "#FCE8E6", "err_h": "#F5C6CB", "err_b": "#991B1B",   # BURNT/WASTE: Crimson
}


def new_canvas(w, h, legend=None):
    fig, ax = plt.subplots(figsize=(w, h), dpi=200)
    fig.patch.set_facecolor(C["bg"])
    ax.set_facecolor(C["bg"])
    ax.set_xlim(0, 100)
    ax.set_ylim(0, 100)
    ax.axis("off")
    ax._aspect_ratio = w / h

    if legend:
        x = 98.5
        for label, fill, edge in reversed(legend):
            bw = max(7.5, len(label) * 0.62 + 2.4)
            x -= bw + 0.8
            ax.add_patch(Rectangle((x, 1.5), bw, 3.4, facecolor=fill, edgecolor=edge, linewidth=1.0, zorder=10))
            ax.text(x + bw / 2, 3.2, label, color=C["ink"], fontsize=7.2, ha="center", va="center", zorder=11)
    return fig, ax


def save_canvas(fig, path: Path):
    path.parent.mkdir(parents=True, exist_ok=True)
    fig.savefig(path, dpi=200, bbox_inches="tight", pad_inches=0.12)
    plt.close(fig)


# --- StarUML Primitives ---
def uml_actor(ax, cx, cy, label, color=C["line"], fill=C["sys_f"]):
    ar = getattr(ax, "_aspect_ratio", 1.6)
    head_h = 3.2
    head_w = head_h / ar
    ax.add_patch(Ellipse((cx, cy + 4.4), head_w, head_h, facecolor=fill, edgecolor=color, linewidth=1.3, zorder=5))
    ax.plot([cx, cx], [cy + 2.8, cy - 1.2], color=color, linewidth=1.3, zorder=5)
    ax.plot([cx - 2.0, cx + 2.0], [cy + 1.5, cy + 1.5], color=color, linewidth=1.3, zorder=5)
    ax.plot([cx, cx - 1.6], [cy - 1.2, cy - 4.2], color=color, linewidth=1.3, zorder=5)
    ax.plot([cx, cx + 1.6], [cy - 1.2, cy - 4.2], color=color, linewidth=1.3, zorder=5)
    ax.text(cx, cy - 6.3, label, color=C["ink"], fontsize=8.0, fontweight="bold", ha="center", va="top", zorder=6)


def uml_usecase(ax, cx, cy, w, h, text, fill, edge, ls="-"):
    ax.add_patch(Ellipse((cx, cy), w, h, facecolor=fill, edgecolor=edge, linewidth=1.3, linestyle=ls, zorder=4))
    ax.text(cx, cy, text, color=C["ink"], fontsize=7.5, ha="center", va="center", linespacing=1.15, zorder=5)


def uml_package(ax, x, y, w, h, title, fill, edge, ls="-"):
    # Classic StarUML package / subsystem tab + frame
    tab_w = min(w * 0.55, max(12.0, len(title) * 0.72 + 2.5))
    ax.add_patch(Rectangle((x, y + h), tab_w, 3.4, facecolor=fill, edgecolor=edge, linewidth=1.2, linestyle=ls, zorder=2))
    ax.text(x + 1.0, y + h + 1.7, title, color=C["ink"], fontsize=8.0, fontweight="bold", va="center", zorder=3)
    ax.add_patch(Rectangle((x, y), w, h, facecolor=fill, edgecolor=edge, linewidth=1.2, linestyle=ls, alpha=0.55, zorder=1))


def uml_class(ax, x, y, w, h, title, attrs, methods, fill, hdr_fill, edge, stereotype="", ls="-"):
    # Classic 3-compartment StarUML Class / Entity rectangle
    ax.add_patch(Rectangle((x, y), w, h, facecolor=fill, edgecolor=edge, linewidth=1.3, linestyle=ls, zorder=3))
    hdr_h = 5.4 if stereotype else 4.2
    ax.add_patch(Rectangle((x, y + h - hdr_h), w, hdr_h, facecolor=hdr_fill, edgecolor=edge, linewidth=1.3, linestyle=ls, zorder=4))
    if stereotype:
        ax.text(x + w / 2, y + h - 1.6, stereotype, color=C["muted"], fontsize=7.0, ha="center", va="center", zorder=5)
        ax.text(x + w / 2, y + h - 3.8, title, color=C["ink"], fontsize=8.4, fontweight="bold", ha="center", va="center", zorder=5)
    else:
        ax.text(x + w / 2, y + h - hdr_h / 2, title, color=C["ink"], fontsize=8.4, fontweight="bold", ha="center", va="center", zorder=5)

    body_h = h - hdr_h
    if methods:
        split_ratio = max(0.35, min(0.68, len(attrs) / max(1, len(attrs) + len(methods))))
        split_y = y + body_h * (1 - split_ratio)
        ax.plot([x, x + w], [split_y, split_y], color=edge, linewidth=1.0, zorder=4)
        ax.text(x + 1.0, (y + h - hdr_h + split_y) / 2, "\n".join(attrs), color=C["ink"],
                fontsize=7.2, ha="left", va="center", linespacing=1.25, zorder=5)
        ax.text(x + 1.0, (y + split_y) / 2, "\n".join(methods), color=C["ink"],
                fontsize=7.2, ha="left", va="center", linespacing=1.25, zorder=5)
    else:
        ax.text(x + 1.0, y + body_h / 2, "\n".join(attrs), color=C["ink"],
                fontsize=7.2, ha="left", va="center", linespacing=1.25, zorder=5)


def uml_state(ax, x, y, w, h, title, desc, fill, hdr_fill, edge, ls="-"):
    ax.add_patch(FancyBboxPatch((x, y), w, h, boxstyle="round,pad=0.1,rounding_size=1.4",
                                facecolor=fill, edgecolor=edge, linewidth=1.3, linestyle=ls, zorder=3))
    hh = 4.2
    ax.plot([x + 0.1, x + w - 0.1], [y + h - hh, y + h - hh], color=edge, linewidth=1.0, zorder=4)
    ax.text(x + w / 2, y + h - hh / 2, title, color=C["ink"], fontsize=8.5, fontweight="bold", ha="center", va="center", zorder=5)
    if desc:
        ax.text(x + w / 2, y + (h - hh) / 2, desc, color=C["ink"], fontsize=7.4, ha="center", va="center", linespacing=1.22, zorder=5)


def uml_initial(ax, cx, cy):
    ar = getattr(ax, "_aspect_ratio", 2.0)
    h = 2.6
    ax.add_patch(Ellipse((cx, cy), h / ar, h, facecolor=C["ink"], edgecolor=C["ink"], zorder=6))


def uml_final(ax, cx, cy):
    ar = getattr(ax, "_aspect_ratio", 2.0)
    h1, h2 = 3.6, 2.0
    ax.add_patch(Ellipse((cx, cy), h1 / ar, h1, facecolor="#FFFFFF", edgecolor=C["ink"], linewidth=1.3, zorder=6))
    ax.add_patch(Ellipse((cx, cy), h2 / ar, h2, facecolor=C["ink"], edgecolor=C["ink"], zorder=7))


def uml_arrow(ax, x1, y1, x2, y2, label="", color=C["line"], ls="-", style="-|>", rad=0.0,
              lpos=0.5, dx=0.0, dy=1.6, hollow=False):
    if hollow:
        arr = FancyArrowPatch((x1, y1), (x2, y2), connectionstyle=f"arc3,rad={rad}",
                              arrowstyle="-|>,head_length=7,head_width=4.5",
                              facecolor="#FFFFFF", edgecolor=color, linewidth=1.2, linestyle=ls, zorder=5)
    else:
        arr = FancyArrowPatch((x1, y1), (x2, y2), connectionstyle=f"arc3,rad={rad}",
                              arrowstyle=style + (",head_length=6,head_width=3.5" if ">" in style else ""),
                              color=color, linewidth=1.2, linestyle=ls, zorder=5)
    ax.add_patch(arr)
    if label:
        mx = x1 + (x2 - x1) * lpos + dx
        my = y1 + (y2 - y1) * lpos + dy
        ax.text(mx, my, label, color=C["ink"], fontsize=7.2, ha="center", va="center",
                bbox=dict(boxstyle="square,pad=0.15", facecolor="#FFFFFF", edgecolor="none", alpha=0.88),
                zorder=7)


def uml_line(ax, x1, y1, x2, y2, label="", color=C["line"], ls="-", lpos=0.5, dx=0, dy=1.4):
    ax.plot([x1, x2], [y1, y2], color=color, linewidth=1.1, linestyle=ls, zorder=3)
    if label:
        mx = x1 + (x2 - x1) * lpos + dx
        my = y1 + (y2 - y1) * lpos + dy
        ax.text(mx, my, label, color=C["ink"], fontsize=7.0, ha="center", va="center",
                bbox=dict(boxstyle="square,pad=0.12", facecolor="#FFFFFF", edgecolor="none", alpha=0.88),
                zorder=6)


# ===========================================================================
# 1. OUT-OF-SHIFT UI FLOW (StarUML Activity Style)
# ===========================================================================
def gen_ui_flow(lang, out_dir):
    vi = lang == "vi"
    legend = [
        ("UI Điều hướng" if vi else "UI Screens", C["sys_f"], C["sys_b"]),
        ("Crew (MVP)", C["kit_f"], C["kit_b"]),
        ("Khóa (Phase 2)" if vi else "Locked (Phase 2)", C["mgr_f"], C["mgr_b"]),
        ("COUNTER / Thoát" if vi else "COUNTER / Exit", C["ctr_f"], C["ctr_b"]),
    ]
    fig, ax = new_canvas(13, 6.4, legend)

    uml_initial(ax, 3.5, 58)
    uml_state(ax, 8, 50, 15, 16, "WebGL Click Gate",
              "Mở khóa AudioContext\n(Autoplay Rule)" if vi else "Unlock AudioContext\n(Autoplay Rule)",
              C["din_f"], C["din_h"], C["din_b"])
    uml_state(ax, 27, 46, 16, 24, "Main Menu",
              "PLAY\nOPTION\nCREDITS\nQUIT",
              C["sys_f"], C["sys_h"], C["sys_b"])

    # PLAY branch
    uml_state(ax, 49, 68, 20, 22, "PLAY — Bước 1" if vi else "PLAY — Step 1",
              "Chọn Bộ Phận:\nCOUNTER | DINING | KITCHEN" if vi else "Select Dept:\nCOUNTER | DINING | KITCHEN",
              C["kit_f"], C["kit_h"], C["kit_b"])
    uml_state(ax, 49, 49, 20, 13, "MANAGER [Locked]",
              "Thông báo: Đang phát triển" if vi else "Alert: In Development",
              C["mgr_f"], C["mgr_h"], C["mgr_b"], ls="--")
    uml_state(ax, 75, 68, 21, 22, "PLAY — Bước 2" if vi else "PLAY — Step 2",
              "Chọn StationCode\n(14 trạm cố định)" if vi else "Select StationCode\n(14 fixed stations)",
              C["kit_f"], C["kit_h"], C["kit_b"])
    uml_state(ax, 75, 43, 21, 16, "Shift Scene",
              "Bản đồ TRỆT – LẦU\n(Scene song song)" if vi else "Ground & Upper Floor\n(Concurrent Scene)",
              C["ok_f"], C["ok_h"], C["ok_b"])

    # Lower secondary screens
    uml_state(ax, 22, 13, 21, 20, "OPTION",
              "Master/BGM/SFX, VI/EN (VT323)\nSubtitle, 16:9, Display Mode" if vi else "Master/BGM/SFX, VI/EN (VT323)\nSubtitle, 16:9, Display Mode",
              C["sys_f"], C["sys_h"], C["sys_b"])
    uml_state(ax, 47, 13, 22, 20, "CREDITS",
              "Tác giả: KaitoDeus\nChính sách Parody & IndexedDB" if vi else "Author: KaitoDeus\nParody Policy & IndexedDB",
              C["sys_f"], C["sys_h"], C["sys_b"])
    uml_state(ax, 73, 13, 23, 20, "QUIT Pop-up",
              "Xác nhận KHÔNG / CÓ\n(WebGL Safe Exit)" if vi else "Confirm NO / YES\n(WebGL Safe Exit)",
              C["ctr_f"], C["ctr_h"], C["ctr_b"])

    uml_arrow(ax, 4.8, 58, 7.8, 58)
    uml_arrow(ax, 23.2, 58, 26.8, 58, "Click")
    uml_arrow(ax, 43.2, 64, 48.8, 78, "PLAY", C["kit_b"])
    uml_arrow(ax, 59, 67.8, 59, 62.2, "Click", C["mgr_b"], ls="--", dy=0, dx=3.2)
    uml_arrow(ax, 69.2, 79, 74.8, 79, "Next", C["kit_b"])
    uml_arrow(ax, 85.5, 67.8, 85.5, 59.2, "Start Shift", C["ok_b"], dy=0, dx=5.2)

    uml_arrow(ax, 31, 45.8, 31, 33.2, "OPTION", C["sys_b"], dy=0, dx=-3.8)
    uml_arrow(ax, 36, 33.2, 36, 45.8, "Save", C["din_b"], dy=0, dx=3.2)
    uml_arrow(ax, 39, 45.8, 55, 33.2, "CREDITS", C["sys_b"], dy=1.5)
    uml_arrow(ax, 43.2, 50, 72.8, 26, "QUIT", C["ctr_b"], dy=1.8)

    save_canvas(fig, out_dir / "01_ui_flow.png")


# ===========================================================================
# 2. USE CASE DIAGRAM (Pure StarUML Stick Actors + System Boundary + Ovals)
# ===========================================================================
def gen_use_case(lang, out_dir):
    vi = lang == "vi"
    legend = [
        ("COUNTER", C["ctr_f"], C["ctr_b"]),
        ("DINING", C["din_f"], C["din_b"]),
        ("KITCHEN", C["kit_f"], C["kit_b"]),
        ("MANAGER (Phase 2)", C["mgr_f"], C["mgr_b"]),
    ]
    fig, ax = new_canvas(13.5, 8.6, legend)

    # Actors on left
    uml_actor(ax, 8, 75, "Khách hàng" if vi else "Customer", C["sys_b"], C["sys_f"])
    uml_actor(ax, 8, 51, "Player (Crew)", C["ok_b"], C["ok_f"])
    uml_actor(ax, 8, 29, "AI Crew", C["kit_b"], C["kit_f"])
    uml_actor(ax, 8, 10, "MANAGER\n(Phase 2)", C["mgr_b"], C["mgr_f"])

    # System Boundary
    ax.add_patch(Rectangle((19, 6.5), 79, 88, facecolor="#FAFAFA", edgecolor=C["ink"], linewidth=1.4, zorder=0))
    ax.text(58.5, 92.8, "JoyChick 95 — Store Operations System", color=C["ink"], fontsize=9.2, fontweight="bold", ha="center", va="center")

    # COUNTER Package
    uml_package(ax, 21, 64, 75, 22, "COUNTER", C["ctr_f"], C["ctr_b"])
    uml_usecase(ax, 32, 79, 19, 7.2, "CA 1 & CA 2\n(Order & Payment)", "#FFFFFF", C["ctr_b"])
    uml_usecase(ax, 56, 79, 21, 7.2, "TAKE HOME\n(Check Note & Pack)", "#FFFFFF", C["ctr_b"])
    uml_usecase(ax, 81, 79, 20, 7.2, "SODA\n(Beverage Prep)", "#FFFFFF", C["ctr_b"])
    uml_usecase(ax, 39, 69, 29, 7.2, "CC & CP\n(Check Zalo, GS & Note bill)", "#FFFFFF", C["ctr_b"])
    uml_usecase(ax, 76, 69, 30, 7.2,
                ("TRANG TRÍ TIỆC [Dynamic]\n(Trang trí tiệc - Phase 2)" if vi else "PARTY DECOR [Dynamic]\n(Party Setup - Phase 2)"),
                C["din_f"], C["din_b"], ls="--")

    # DINING Package
    uml_package(ax, 21, 44.5, 75, 14.5, "DINING", C["din_f"], C["din_b"])
    uml_usecase(ax, 33, 51.5, 20, 7.5,
                ("TRỆT\n(Hỗ trợ & dọn trệt)" if vi else "GROUND FLOOR\n(Support & Clear)"),
                "#FFFFFF", C["din_b"])
    uml_usecase(ax, 58, 51.5, 20, 7.5,
                ("LẦU\n(Hỗ trợ & dọn lầu)" if vi else "UPPER FLOOR\n(Support & Clear)"),
                "#FFFFFF", C["din_b"])
    uml_usecase(ax, 83, 51.5, 21, 7.5, "2NDTC [Dynamic]\n(Upsell - Phase 2)", C["din_f"], C["din_b"], ls="--")

    # KITCHEN Package
    uml_package(ax, 21, 18.5, 75, 21, "KITCHEN", C["kit_f"], C["kit_b"])
    uml_usecase(ax, 31, 33.5, 17, 6.8, "FRYMAN\n(Bread & Fry)", "#FFFFFF", C["kit_b"])
    uml_usecase(ax, 50, 33.5, 17, 6.8, "PANTRY\n(Check HDT & Sides)", "#FFFFFF", C["kit_b"])
    uml_usecase(ax, 69, 33.5, 17, 6.8,
                ("CƠM/BURGER\n(Đạt GS)" if vi else "RICE/BURGER\n(Meet GS)"),
                "#FFFFFF", C["kit_b"])
    uml_usecase(ax, 87, 33.5, 15, 6.8,
                ("KHOAI\n(Chiên & chia)" if vi else "FRIES\n(Fry & Portion)"),
                "#FFFFFF", C["kit_b"])
    uml_usecase(ax, 33, 23.5, 20, 6.8, "BACK UP\n(FIFO & Waste)", "#FFFFFF", C["kit_b"])
    uml_usecase(ax, 58, 23.5, 20, 6.8, "PC\n(QC & GS Output)", "#FFFFFF", C["kit_b"])
    uml_usecase(ax, 83, 23.5, 21, 6.8, "MASCOT [Dynamic]\n(Party Joy - Phase 2)", C["din_f"], C["din_b"], ls="--")

    # MANAGER Package
    uml_package(ax, 21, 7.5, 75, 7.0, "MANAGER (Phase 2)", C["mgr_f"], C["mgr_b"], ls="--")
    uml_usecase(ax, 58.5, 11.0, 56, 5.2, "Shift Scheduling (Total Hour), Toggle DailyDuty, Aura & P&L", "#FFFFFF", C["mgr_b"], ls="--")

    # Associations (clean straight/curved UML lines, zero overlap)
    uml_line(ax, 10.5, 76.5, 22.5, 79, color=C["sys_b"])
    arr_th = FancyArrowPatch((10.5, 78.0), (56, 82.6), connectionstyle="arc3,rad=-0.11",
                             arrowstyle="-", color=C["sys_b"], linewidth=1.1, zorder=3)
    ax.add_patch(arr_th)
    uml_line(ax, 10.5, 74, 23.0, 52, color=C["sys_b"])

    uml_line(ax, 10.5, 53, 21.0, 74, color=C["ok_b"])
    uml_line(ax, 10.5, 51, 21.0, 51.5, color=C["ok_b"])
    uml_line(ax, 10.5, 49, 21.0, 32, color=C["ok_b"])

    uml_line(ax, 10.5, 31, 21.0, 71, color=C["kit_b"], ls="--")
    uml_line(ax, 10.5, 29, 21.0, 49, color=C["kit_b"], ls="--")
    uml_line(ax, 10.5, 27, 21.0, 27, color=C["kit_b"], ls="--")

    uml_line(ax, 10.5, 11, 30.5, 11, color=C["mgr_b"], ls="--")

    save_canvas(fig, out_dir / "02_use_case.png")


# ===========================================================================
# 3. C# CLASS ARCHITECTURE (Pure 3-Compartment StarUML Class Boxes)
# ===========================================================================
def gen_class_arch(lang, out_dir):
    legend = [
        ("«enumeration»", C["enum_f"], C["enum_b"]),
        ("«interface»", C["kit_f"], C["kit_b"]),
        ("Core Class", C["sys_f"], C["sys_b"]),
        ("Phase 2", C["mgr_f"], C["mgr_b"]),
        ("Shift / Queue", C["ctr_f"], C["ctr_b"]),
    ]
    fig, ax = new_canvas(13.5, 8.4, legend)

    uml_class(ax, 2.5, 67, 20, 25, "Department",
              ["Counter", "Dining", "Kitchen", "Management"], [],
              C["enum_f"], C["enum_h"], C["enum_b"], stereotype="«enumeration»")

    uml_class(ax, 25.5, 60, 25, 32, "StationCode",
              ["CA_1, CA_2, TAKE_HOME", "SODA, CC, CP", "GROUND_FLOOR, UPPER_FLOOR",
               "PANTRY, FRYMAN, BACK_UP", "RICE_BURGER, FRIES, PC"], [],
              C["enum_f"], C["enum_h"], C["enum_b"], stereotype="«enumeration»")

    uml_class(ax, 53.5, 67, 20, 25, "DailyDutyType",
              ["None", "PARTY_DECOR", "SECOND_TC", "MASCOT"], [],
              C["enum_f"], C["enum_h"], C["enum_b"], stereotype="«enumeration»")

    uml_class(ax, 76.5, 67, 21, 25, "IInteractable",
              [], ["+CanInteract(StaffAgent): bool", "+Interact(StaffAgent): void"],
              C["kit_f"], C["kit_h"], C["kit_b"], stereotype="«interface»")

    uml_class(ax, 24, 31, 35, 23, "StaffAgent",
              ["+staffId: string", "+assignedDept: Department", "+primaryStation: StationCode",
               "+optionalDailyDuty: DailyDutyType", "+allowedDepts: List<Department>", "+isPlayerControlled: bool"],
              ["+CanOperate(dept, duty): bool"],
              C["sys_f"], C["sys_h"], C["sys_b"])

    uml_class(ax, 66, 33, 31.5, 21, "StationBase",
              ["#ownerDept: Department", "#stationCode: StationCode"],
              ["+CanInteract(StaffAgent): bool", "+Interact(StaffAgent): void"],
              C["kit_f"], C["kit_h"], C["kit_b"])

    uml_class(ax, 2.5, 7, 30, 18, "ManagerAgent",
              ["+auraRadius: float"],
              ["+AssignShiftRoster(ShiftSchedule): void", "+ToggleDailyDuty(StaffAgent, duty): void"],
              C["mgr_f"], C["mgr_h"], C["mgr_b"], ls="--")

    uml_class(ax, 35.5, 7, 28, 18, "ShiftSchedule",
              ["+shiftIndex: int", "+totalHours: float", "+dailySalesTarget: float", "+slots: List<ShiftSlot>"],
              [],
              C["ctr_f"], C["ctr_h"], C["ctr_b"])

    uml_class(ax, 66.5, 7, 31, 18, "TaskQueueManager",
              ["+pendingTasks: List<TaskItem>"],
              ["+EnqueueTask(dept, station, duty): void", "+ClaimTask(StaffAgent): TaskItem"],
              C["ctr_f"], C["ctr_h"], C["ctr_b"])

    # UML Relationships
    uml_arrow(ax, 12.5, 67, 24, 46, "belongs_to", C["enum_b"], style="->")
    uml_arrow(ax, 38, 60, 38, 54, "assigned", C["enum_b"], style="->", dy=0, dx=4.2)
    uml_arrow(ax, 63.5, 67, 52, 54, "optional", C["enum_b"], style="->", dy=0, dx=4.2)
    uml_arrow(ax, 87, 67, 87, 54, "«realize»", C["kit_b"], ls="--", hollow=True, dy=0, dx=4.2)

    uml_arrow(ax, 17.5, 25, 31, 31, "inherits", C["mgr_b"], hollow=True, dy=1.8, dx=-2.5)
    uml_arrow(ax, 48, 25, 48, 31, "configures", C["ctr_b"], style="->", dy=0, dx=4.5)
    uml_arrow(ax, 59, 39, 66.5, 17, "requests_task", C["ctr_b"], style="->", dy=1.6)
    uml_arrow(ax, 59, 43, 66, 43, "interacts", C["sys_b"], style="->", dy=1.6)

    save_canvas(fig, out_dir / "03_class_architecture.png")


# ===========================================================================
# 4. SEQUENCE DIAGRAM (StarUML Stick Actor, Lifelines, Activation Bars, Alt Frame)
# ===========================================================================
def gen_order_sequence(lang, out_dir):
    vi = lang == "vi"
    legend = [
        ("Khách hàng" if vi else "Customer", C["sys_f"], C["sys_b"]),
        ("COUNTER", C["ctr_f"], C["ctr_b"]),
        ("KITCHEN", C["kit_f"], C["kit_b"]),
        ("DINING", C["din_f"], C["din_b"]),
    ]
    fig, ax = new_canvas(13.5, 8.6, legend)

    # Stick Actor for Customer
    uml_actor(ax, 7, 87, "Khách hàng" if vi else "Customer", C["sys_b"], C["sys_f"])
    ax.plot([7, 7], [8, 79], color=C["sys_b"], linestyle="--", linewidth=1.1, zorder=1)

    parts = [
        (21, "CA 1 / CA 2", C["ctr_f"], C["ctr_b"]),
        (36, "SODA", C["ctr_f"], C["ctr_b"]),
        (51, "TAKE HOME", C["ctr_f"], C["ctr_b"]),
        (67, "KITCHEN", C["kit_f"], C["kit_b"]),
        (82, "BACK UP / PC", C["kit_f"], C["kit_b"]),
        (94, "DINING\n(TRỆT / LẦU)" if vi else "DINING\n(GROUND / UPPER)", C["din_f"], C["din_b"]),
    ]
    for cx, name, f, b in parts:
        ax.add_patch(Rectangle((cx - 5.5, 84), 11, 6.8, facecolor=f, edgecolor=b, linewidth=1.2, zorder=4))
        ax.text(cx, 87.4, name, color=C["ink"], fontsize=7.8, fontweight="bold", ha="center", va="center", zorder=5)
        ax.plot([cx, cx], [8, 84], color=b, linestyle="--", linewidth=1.1, zorder=1)

    # Activation bars
    bars = [
        (21, 52, 26, C["ctr_f"], C["ctr_b"]),
        (36, 44, 22, C["ctr_f"], C["ctr_b"]),
        (67, 52, 20, C["kit_f"], C["kit_b"]),
        (51, 11, 11, C["ctr_f"], C["ctr_b"]),
        (94, 29, 7, C["din_f"], C["din_b"]),
    ]
    for cx, yb, hb, f, b in bars:
        ax.add_patch(Rectangle((cx - 0.7, yb), 1.4, hb, facecolor=f, edgecolor=b, linewidth=1.0, zorder=3))

    # Combined Fragment alt/else with StarUML folded pentagon tab
    ax.add_patch(Rectangle((3, 9.5), 94, 42.5, facecolor="none", edgecolor=C["line"], linewidth=1.2, zorder=2))
    ax.plot([3, 97], [27, 27], color=C["line"], linestyle="--", linewidth=1.1, zorder=2)

    # Pentagon tab for alt
    tab = Polygon([[3, 52], [11, 52], [11, 49.5], [9.5, 48], [3, 48]], closed=True,
                  facecolor="#EEEEEE", edgecolor=C["line"], linewidth=1.1, zorder=5)
    ax.add_patch(tab)
    ax.text(6.6, 50.1, "alt", color=C["ink"], fontsize=7.8, fontweight="bold", ha="center", va="center", zorder=6)
    ax.text(12.2, 50.0, "[Dine-in: TRỆT / LẦU]" if vi else "[Dine-in: GROUND / UPPER FLOOR]",
            color=C["din_b"], fontsize=7.6, fontweight="bold", va="center",
            bbox=dict(boxstyle="square,pad=0.15", facecolor="#FFFFFF", edgecolor="none"), zorder=6)
    ax.text(5.0, 25.2, "[Take-home]", color=C["ctr_b"], fontsize=7.6, fontweight="bold", va="center",
            bbox=dict(boxstyle="square,pad=0.15", facecolor="#FFFFFF", edgecolor="none"), zorder=6)

    # Messages
    uml_arrow(ax, 7, 77, 20.3, 77, "1. Gọi món & Thanh toán" if vi else "1. Order & Pay", C["sys_b"], style="-|>")
    uml_arrow(ax, 21.7, 71, 66.3, 71, "2. Đẩy OrderTicket lên KDS" if vi else "2. Push OrderTicket to KDS", C["ctr_b"], style="-|>")
    uml_arrow(ax, 21.7, 65, 35.3, 65, "3. Yêu cầu nước" if vi else "3. Request drinks", C["ctr_b"], style="-|>")
    uml_arrow(ax, 82, 60, 67.7, 60, "4. Tiếp liệu FIFO & Check GS (PC)" if vi else "4. FIFO & GS check (PC)", C["kit_b"], ls="--", style="->")
    uml_arrow(ax, 66.3, 55, 21.7, 55, "5. Chuyển món chín" if vi else "5. Deliver food", C["kit_b"], ls="--", style="->")

    uml_arrow(ax, 35.3, 45, 21.7, 45, "6a. Giao nước vào khay" if vi else "6a. Drinks onto tray", C["ctr_b"], ls="--", style="->")
    uml_arrow(ax, 20.3, 40, 7, 40, "7a. Giao khay ăn tại chỗ" if vi else "7a. Serve dine-in tray", C["ctr_b"], style="-|>")
    uml_arrow(ax, 7, 35, 93.3, 35, "8a. Dùng bữa & Để lại khay bẩn" if vi else "8a. Dine & leave dirty tray", C["sys_b"], style="-|>")
    # Self-message on DINING
    ax.plot([94.7, 98.2, 98.2, 94.9], [32.5, 32.5, 29.8, 29.8], color=C["din_b"], linewidth=1.2, zorder=5)
    uml_arrow(ax, 96.5, 29.8, 94.7, 29.8, "", C["din_b"], style="-|>")
    ax.text(89.5, 31.1, "9a. Dọn & Lau" if vi else "9a. Bus & Wipe", color=C["din_b"], fontsize=7.0, fontweight="bold",
            ha="right", va="center", bbox=dict(boxstyle="square,pad=0.1", facecolor="#FFFFFF", edgecolor="none"), zorder=6)

    uml_arrow(ax, 36, 21, 50.3, 21, "6b. Chuyển nước" if vi else "6b. Route drinks", C["ctr_b"], ls="--", style="->")
    uml_arrow(ax, 67, 16.5, 51.7, 16.5, "7b. Chuyển món ăn" if vi else "7b. Route food", C["kit_b"], ls="--", style="->")
    uml_arrow(ax, 50.3, 12, 7, 12, "8b. Check note, gạch đơn, đóng túi & giao" if vi else "8b. Check notes, cross off, pack & hand off", C["ctr_b"], style="-|>")

    save_canvas(fig, out_dir / "04_order_sequence.png")


# ===========================================================================
# 5, 6, 7. STATE MACHINES (StarUML Initial/Final Bullseye + Rounded States)
# ===========================================================================
def gen_kitchen_fsm(lang, out_dir):
    vi = lang == "vi"
    legend = [
        ("Chuẩn bị / Chiên" if vi else "Prep / Fry", C["kit_f"], C["kit_b"]),
        ("Giữ nhiệt / Giao" if vi else "Hold / Served", C["ok_f"], C["ok_b"]),
        ("Cháy / Hủy Waste" if vi else "Burnt / Waste", C["err_f"], C["err_b"]),
    ]
    fig, ax = new_canvas(13, 5.8, legend)

    uml_initial(ax, 3.5, 68)
    uml_state(ax, 8, 57, 15, 21, "ColdStock", "Kho lạnh < 5°C\n(Xuất FIFO)" if vi else "Cold < 5°C\n(FIFO pull)", C["sys_f"], C["sys_h"], C["sys_b"])
    uml_state(ax, 28, 57, 15, 21, "Prepping", "Tẩm bột khô &\nNghỉ bột" if vi else "Breading &\nResting", C["kit_f"], C["kit_h"], C["kit_b"])
    uml_state(ax, 48, 57, 17, 21, "Frying", "Chiên áp suất (9–11s)\nNhắc đảo / Lọc dầu" if vi else "Fryer (9–11s)\nToss / Filter", C["din_f"], C["din_h"], C["din_b"])
    uml_state(ax, 71, 57, 17, 21, "HotHolding", "Tủ giữ nhiệt\nHạn 60p quy đổi" if vi else "Holding cabinet\n60m scaled", C["ok_f"], C["ok_h"], C["ok_b"])

    uml_state(ax, 71, 16, 17, 19, "Delivered", "Giao CA / TAKE HOME" if vi else "Via CA / TAKE HOME", C["ok_f"], C["ok_h"], C["ok_b"])
    uml_state(ax, 48, 18, 17, 17, "Burnt", "Quá giờ không vớt" if vi else "Overcooked", C["err_f"], C["err_h"], C["err_b"])
    uml_state(ax, 23, 16, 19, 19, "Waste", "BACK UP hủy &\nGhi hao hụt" if vi else "BACK UP discards\n& logs loss", C["err_f"], C["err_h"], C["err_b"])

    uml_final(ax, 94, 25.5)
    uml_final(ax, 14, 25.5)

    uml_arrow(ax, 4.8, 68, 7.8, 68)
    uml_arrow(ax, 23.2, 68, 27.8, 68, "Pull", C["sys_b"])
    uml_arrow(ax, 43.2, 68, 47.8, 68, "Rest", C["kit_b"])
    uml_arrow(ax, 65.2, 68, 70.8, 68, "Chín" if vi else "Done", C["ok_b"])
    uml_arrow(ax, 79.5, 56.8, 79.5, 35.2, "Kịp hạn" if vi else "On time", C["ok_b"], dy=0, dx=4.2)
    uml_arrow(ax, 88.2, 25.5, 92.2, 25.5, "", C["ok_b"])

    uml_arrow(ax, 56.5, 56.8, 56.5, 35.2, "Quá giờ" if vi else "Overdue", C["err_b"], dy=0, dx=4.2)
    uml_arrow(ax, 47.8, 26, 42.2, 26, "Hủy" if vi else "Discard", C["err_b"])
    uml_arrow(ax, 71, 59, 42.2, 33, "Hết Holding Time" if vi else "Holding Expired", C["err_b"], lpos=0.28, dy=2.2)
    uml_arrow(ax, 22.8, 25.5, 15.8, 25.5, "", C["err_b"])

    save_canvas(fig, out_dir / "05_kitchen_batch_fsm.png")


def gen_dining_fsm(lang, out_dir):
    vi = lang == "vi"
    legend = [
        ("Sẵn sàng" if vi else "Ready", C["ok_f"], C["ok_b"]),
        ("Đang dùng" if vi else "In Use", C["sys_f"], C["sys_b"]),
        ("Bẩn / Khóa" if vi else "Dirty Locked", C["err_f"], C["err_b"]),
        ("Đang dọn" if vi else "Cleaning", C["din_f"], C["din_b"]),
    ]
    fig, ax = new_canvas(12.5, 5.2, legend)

    uml_initial(ax, 3.5, 55)
    uml_state(ax, 8, 42, 17, 24, "CleanEmpty", "Sẵn sàng đón khách" if vi else "Ready for guests", C["ok_f"], C["ok_h"], C["ok_b"])
    uml_state(ax, 31, 61, 18, 23, "Occupied", "Khách ngồi dùng bữa\n(TRỆT / LẦU)" if vi else "Guests dining\n(Ground / Upper)", C["sys_f"], C["sys_h"], C["sys_b"])
    uml_state(ax, 56, 61, 18, 23, "DirtyLocked", "Khay bẩn khóa bàn" if vi else "Dirty tray locks table", C["err_f"], C["err_h"], C["err_b"])
    uml_state(ax, 75, 26, 20, 23, "BeingCleaned", "Crew TRỆT / LẦU\nthu dọn & lau" if vi else "Ground / Upper Crew\nbus & wipe", C["din_f"], C["din_h"], C["din_b"])

    uml_arrow(ax, 4.8, 55, 7.8, 55)
    uml_arrow(ax, 25.2, 58, 30.8, 70, "Khách ngồi" if vi else "Seated", C["sys_b"], dy=2.4)
    uml_arrow(ax, 49.2, 72.5, 55.8, 72.5, "Ăn xong" if vi else "Finished", C["err_b"], dy=2.2)
    uml_arrow(ax, 74.2, 68, 85, 49.2, "ClaimTask", C["din_b"], dy=1.8, dx=3.8)
    uml_arrow(ax, 74.8, 37, 25.2, 47, "Lau sạch → Mở khóa bàn & +C" if vi else "Cleaned → Unlock & +C", C["ok_b"], dy=-2.5)

    save_canvas(fig, out_dir / "06_dining_table_fsm.png")


def gen_shift_fsm(lang, out_dir):
    vi = lang == "vi"
    legend = [
        ("Thiết lập" if vi else "Setup", C["sys_f"], C["sys_b"]),
        ("Vận hành" if vi else "Service", C["kit_f"], C["kit_b"]),
        ("Tổng kết & Lưu" if vi else "Close & Save", C["ok_f"], C["ok_b"]),
    ]
    fig, ax = new_canvas(13, 4.6, legend)

    uml_initial(ax, 3.0, 52)
    states = [
        (7, "ShiftSetup", "Chọn Bộ phận &\nStationCode" if vi else "Select Dept &\nStationCode", C["sys_f"], C["sys_h"], C["sys_b"]),
        (25, "OpeningPrep", "Đầu ca: Briefing,\nbật máy, FIFO" if vi else "Opening: Briefing,\npower on, FIFO", C["din_f"], C["din_h"], C["din_b"]),
        (43, "ActiveService", "Trong ca: Đơn hàng,\nbếp, dọn bàn" if vi else "Active: Orders,\ncooking, clearing", C["kit_f"], C["kit_h"], C["kit_b"]),
        (61, "ShiftClosing", "Cuối ca: Doanh thu,\nWaste, F-S-C" if vi else "Closing: Sales,\nWaste, F-S-C", C["ctr_f"], C["ctr_h"], C["ctr_b"]),
        (79, "SavedSummary", "Lưu JSON vào\nIndexedDB" if vi else "Save JSON to\nIndexedDB", C["ok_f"], C["ok_h"], C["ok_b"]),
    ]
    for x, t, b, f, h, e in states:
        uml_state(ax, x, 30, 15.5, 42, t, b, f, h, e)
    uml_final(ax, 97.2, 51)

    uml_arrow(ax, 4.2, 52, 6.8, 52)
    for i in range(4):
        uml_arrow(ax, states[i][0] + 15.6, 51, states[i + 1][0] - 0.2, 51)
    uml_arrow(ax, 94.6, 51, 95.5, 51)
    uml_arrow(ax, 86.7, 29.8, 14.7, 29.8, "Ngày tiếp theo / Main Menu" if vi else "Next Day / Main Menu", C["sys_b"], rad=-0.09, dy=-3.5)

    save_canvas(fig, out_dir / "07_shift_lifecycle_fsm.png")


# ===========================================================================
# 8. DATA MODEL ERD (StarUML Entity Tables + Cardinalities)
# ===========================================================================
def gen_erd(lang, out_dir):
    vi = lang == "vi"
    legend = [
        ("Lịch ca" if vi else "Shift Roster", C["mgr_f"], C["mgr_b"]),
        ("Đơn hàng" if vi else "Orders", C["ctr_f"], C["ctr_b"]),
        ("Thực đơn" if vi else "Menu", C["kit_f"], C["kit_b"]),
    ]
    fig, ax = new_canvas(13, 7.6, legend)

    uml_class(ax, 4, 56, 28, 33, "SHIFT_SCHEDULE",
              ["PK  dayNumber : int", "    shiftNumber : int (1 | 2)",
               "    totalHours : float (102 | 85)", "    salesTarget : int (50,000,000)",
               "    laborRatioPercent : float (5.4%)"],
              [], C["mgr_f"], C["mgr_h"], C["mgr_b"])

    uml_class(ax, 4, 10, 32, 35, "SHIFT_SLOT",
              ["PK  slotId : string", "FK  dayNumber : int",
               "    department : string", "    stationCode : string (14 codes)",
               "    dynamicDuty : string (3 duties)", "    fromHour, toHour, totalHour : float"],
              [], C["mgr_f"], C["mgr_h"], C["mgr_b"])

    uml_class(ax, 41, 56, 28, 33, "ORDER_TICKET",
              ["PK  orderId : string", "FK  dayNumber : int",
               "    cashierStation : string (CA_1|CA_2)", "    fulfillmentType : string",
               "    status : string", "    createdAt : float"],
              [], C["ctr_f"], C["ctr_h"], C["ctr_b"])

    uml_class(ax, 41, 10, 28, 28, "ORDER_LINE",
              ["FK  orderId : string", "FK  itemId : string", "    quantity : int"],
              [], C["ctr_f"], C["ctr_h"], C["ctr_b"])

    uml_class(ax, 74, 32, 23.5, 34, "MENU_ITEM",
              ["PK  itemId : string", "    displayName : string",
               "    prepStation : string", "    sellPrice : int",
               "    costPrice : int", "    prepSeconds : float"],
              [], C["kit_f"], C["kit_h"], C["kit_b"])

    uml_line(ax, 18, 56, 18, 45, "1 : 1..* (has_assignments)", C["mgr_b"], dy=0, dx=9.2)
    uml_line(ax, 32, 72.5, 41, 72.5, "1 : 0..*", C["ctr_b"], dy=1.8)
    uml_line(ax, 55, 56, 55, 38, "1 : 1..* (includes)", C["ctr_b"], dy=0, dx=6.2)
    uml_line(ax, 74, 42, 69, 25, "1 : 0..*", C["kit_b"], lpos=0.45, dx=2.5, dy=-2.0)

    save_canvas(fig, out_dir / "08_data_erd.png")


# ===========================================================================
# 9. 7-MONTH ROADMAP (Clean StarUML Milestone Flow)
# ===========================================================================
def gen_roadmap(lang, out_dir):
    vi = lang == "vi"
    legend = [
        ("Tháng 0 (Phân tích)" if vi else "Month 0 (Analysis)", C["sys_f"], C["sys_b"]),
        ("Tháng 1–3 (MVP)" if vi else "Months 1–3 (MVP)", C["kit_f"], C["kit_b"]),
        ("Tháng 4–6 (Phase 2)" if vi else "Months 4–6 (Phase 2)", C["din_f"], C["din_b"]),
        ("WebGL Smoke Build", C["ctr_f"], C["ctr_b"]),
    ]
    fig, ax = new_canvas(13.5, 5.8, legend)

    nodes = [
        (2.5, "Tháng 0" if vi else "Month 0", "SRS, Diagrams,\nPrototype & Wireframe", C["sys_f"], C["sys_h"], C["sys_b"], None),
        (16.2, "Tháng 1" if vi else "Month 1", "Unity 2D URP, Git,\nVT323 & IInteractable", C["kit_f"], C["kit_h"], C["kit_b"], "WebGL #1"),
        (29.9, "Tháng 2" if vi else "Month 2", "Counter + Kitchen\n(Slice Tầng Trệt)" if vi else "Counter + Kitchen\n(Ground Floor Slice)", C["kit_f"], C["kit_h"], C["kit_b"], "WebGL #2"),
        (43.6, "Tháng 3" if vi else "Month 3", "Đa tầng, Dining,\nCrew AI & F-S-C (MVP)" if vi else "Multi-Floor, Dining,\nCrew AI & F-S-C (MVP)", C["kit_f"], C["kit_h"], C["kit_b"], "WebGL #3 (MVP)"),
        (57.3, "Tháng 4" if vi else "Month 4", "Pixel Art (Point),\nAudio & Manager", C["din_f"], C["din_h"], C["din_b"], "WebGL #4"),
        (71.0, "Tháng 5" if vi else "Month 5", "Shipper, Mưa SG,\nKids Party & Audit" if vi else "Delivery, Rainstorm,\nKids Party & Audit", C["din_f"], C["din_h"], C["din_b"], "WebGL #5"),
        (84.7, "Tháng 6" if vi else "Month 6", "Playtest, Brotli (.br)\n& Custom Domain", C["ok_f"], C["ok_h"], C["ok_b"], "LAUNCH"),
    ]
    for x, t, b, f, h, e, badge in nodes:
        uml_state(ax, x, 42, 12.2, 38, t, b, f, h, e)
        if badge:
            ax.add_patch(Rectangle((x + 0.6, 18), 11.0, 9.5, facecolor=C["ctr_f"], edgecolor=C["ctr_b"], linewidth=1.1, zorder=4))
            ax.text(x + 6.1, 22.7, badge, color=C["ink"], fontsize=7.4, fontweight="bold", ha="center", va="center", zorder=5)
            uml_arrow(ax, x + 6.1, 41.8, x + 6.1, 27.7, "", C["ctr_b"], ls="--")

    for i in range(6):
        uml_arrow(ax, nodes[i][0] + 12.3, 61, nodes[i + 1][0] - 0.2, 61)

    save_canvas(fig, out_dir / "09_roadmap_7_months.png")


def generate_all_diagrams():
    if OLD_VI_DIR.exists():
        shutil.rmtree(OLD_VI_DIR)
    for lang, out_dir in [("en", DIAG_DIR_EN), ("vi", DIAG_DIR_VI)]:
        gen_ui_flow(lang, out_dir)
        gen_use_case(lang, out_dir)
        gen_class_arch(lang, out_dir)
        gen_order_sequence(lang, out_dir)
        gen_kitchen_fsm(lang, out_dir)
        gen_dining_fsm(lang, out_dir)
        gen_shift_fsm(lang, out_dir)
        gen_erd(lang, out_dir)
        gen_roadmap(lang, out_dir)


# ---------------------------------------------------------------------------
# MICROSOFT WORD (.DOCX) EXPORTER
# ---------------------------------------------------------------------------
def set_cell_bg(cell, hex_color):
    shading = parse_xml(f'<w:shd {nsdecls("w")} w:fill="{hex_color}"/>')
    cell._tc.get_or_add_tcPr().append(shading)


def set_cell_margins(cell, top=75, bottom=75, left=110, right=110):
    tcPr = cell._tc.get_or_add_tcPr()
    tcMar = OxmlElement("w:tcMar")
    for side, val in [("top", top), ("bottom", bottom), ("left", left), ("right", right)]:
        node = OxmlElement(f"w:{side}")
        node.set(qn("w:w"), str(val))
        node.set(qn("w:type"), "dxa")
        tcMar.append(node)
    tcPr.append(tcMar)


def set_table_borders(table, color="CCCCCC"):
    tblPr = table._tbl.tblPr
    borders = parse_xml(
        f'<w:tblBorders {nsdecls("w")}>'
        f'<w:top w:val="single" w:sz="6" w:space="0" w:color="{color}"/>'
        f'<w:bottom w:val="single" w:sz="8" w:space="0" w:color="2A1D1B"/>'
        f'<w:left w:val="single" w:sz="4" w:space="0" w:color="{color}"/>'
        f'<w:right w:val="single" w:sz="4" w:space="0" w:color="{color}"/>'
        f'<w:insideH w:val="single" w:sz="4" w:space="0" w:color="{color}"/>'
        f'<w:insideV w:val="single" w:sz="4" w:space="0" w:color="{color}"/>'
        f'</w:tblBorders>'
    )
    tblPr.append(borders)


def add_page_number_footer(section, footer_text):
    footer = section.footer
    p = footer.paragraphs[0]
    p.alignment = WD_ALIGN_PARAGRAPH.RIGHT
    run_left = p.add_run(f"{footer_text}   |   Page ")
    run_left.font.name = FONT_FAMILY
    run_left.font.size = Pt(8.5)
    run_left.font.color.rgb = RGBColor(0x66, 0x66, 0x66)

    p._p.append(parse_xml(r'<w:fldSimple %s w:instr="PAGE"/>' % nsdecls("w")))
    run_mid = p.add_run(" / ")
    run_mid.font.name = FONT_FAMILY
    run_mid.font.size = Pt(8.5)
    run_mid.font.color.rgb = RGBColor(0x66, 0x66, 0x66)
    p._p.append(parse_xml(r'<w:fldSimple %s w:instr="NUMPAGES"/>' % nsdecls("w")))


def add_inline_formatted(paragraph, text, base_size=10.2, base_color=RGBColor(0x1F, 0x1F, 0x1F)):
    text = re.sub(r"\[([^\]]+)\]\(([^)]+)\)", r"\1", text)
    text = text.replace("<br>", "\n")

    pattern = re.compile(r"(\*\*[^*]+\*\*|`[^`]+`|\*[^*]+\*)")
    pos = 0
    for m in pattern.finditer(text):
        if m.start() > pos:
            r = paragraph.add_run(text[pos:m.start()])
            r.font.name = FONT_FAMILY
            r.font.size = Pt(base_size)
            r.font.color.rgb = base_color
        tok = m.group(0)
        if tok.startswith("**") and tok.endswith("**"):
            r = paragraph.add_run(tok[2:-2])
            r.bold = True
            r.font.name = FONT_FAMILY
            r.font.size = Pt(base_size)
            r.font.color.rgb = base_color
        elif tok.startswith("`") and tok.endswith("`"):
            r = paragraph.add_run(tok[1:-1])
            r.font.name = "Consolas"
            r.font.size = Pt(max(8.8, base_size - 0.6))
            r.font.color.rgb = RGBColor(0x8E, 0x22, 0x20)
        elif tok.startswith("*") and tok.endswith("*"):
            r = paragraph.add_run(tok[1:-1])
            r.italic = True
            r.font.name = FONT_FAMILY
            r.font.size = Pt(base_size)
            r.font.color.rgb = base_color
        pos = m.end()
    if pos < len(text):
        r = paragraph.add_run(text[pos:])
        r.font.name = FONT_FAMILY
        r.font.size = Pt(base_size)
        r.font.color.rgb = base_color


def md_to_docx(md_path: Path, docx_path: Path, lang: str):
    vi = lang == "vi"
    base_dir = md_path.parent
    lines = md_path.read_text(encoding="utf-8").splitlines()

    doc = Document()
    section = doc.sections[0]
    section.top_margin = Inches(0.8)
    section.bottom_margin = Inches(0.8)
    section.left_margin = Inches(0.85)
    section.right_margin = Inches(0.85)
    section.different_first_page_header_footer = True

    hdr = section.header.paragraphs[0]
    hdr.alignment = WD_ALIGN_PARAGRAPH.LEFT
    hr = hdr.add_run("JoyChick 95 — Đặc tả Yêu cầu Phần mềm (SRS)" if vi else "JoyChick 95 — Software Requirements Specification (SRS)")
    hr.font.name = FONT_FAMILY
    hr.font.size = Pt(8.5)
    hr.font.color.rgb = RGBColor(0x66, 0x66, 0x66)

    add_page_number_footer(section, "JoyChick 95 SRS v1.0 (2026-11-28)")

    normal = doc.styles["Normal"]
    normal.font.name = FONT_FAMILY
    normal.font.size = Pt(10.5)
    normal.font.color.rgb = RGBColor(0x1F, 0x1F, 0x1F)

    # Cover Page
    p_kicker = doc.add_paragraph()
    p_kicker.paragraph_format.space_before = Pt(32)
    rk = p_kicker.add_run("TÀI LIỆU ĐẶC TẢ YÊU CẦU PHẦN MỀM" if vi else "SOFTWARE REQUIREMENTS SPECIFICATION")
    rk.bold = True
    rk.font.name = FONT_FAMILY
    rk.font.size = Pt(12)
    rk.font.color.rgb = RGBColor(0xC9, 0x3B, 0x2B)

    p_title = doc.add_paragraph()
    p_title.paragraph_format.space_before = Pt(4)
    p_title.paragraph_format.space_after = Pt(4)
    rt = p_title.add_run("JoyChick 95")
    rt.bold = True
    rt.font.name = FONT_FAMILY
    rt.font.size = Pt(30)
    rt.font.color.rgb = RGBColor(0x2A, 0x1D, 0x1B)

    p_sub = doc.add_paragraph()
    p_sub.paragraph_format.space_after = Pt(14)
    rs = p_sub.add_run(
        "Game Mô Phỏng Vận Hành Cửa Hàng Gà Rán Đa Tầng — 2D Pixel Art (Unity 2D URP → WebGL)"
        if vi else
        "Multi-Floor 2D Pixel Art Fried-Chicken Store Simulation — Unity 2D URP → WebGL"
    )
    rs.font.name = FONT_FAMILY
    rs.font.size = Pt(12.5)
    rs.font.color.rgb = RGBColor(0x2D, 0x75, 0x6B)

    cover_img = ROOT / "prototype" / "assets" / "menu_main.jpg"
    if cover_img.exists():
        p_img = doc.add_paragraph()
        p_img.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p_img.paragraph_format.space_after = Pt(14)
        p_img.add_run().add_picture(str(cover_img), width=Inches(5.0))

    meta_rows = [
        ("Mã tài liệu / Document ID", "JC95-SRS-001"),
        ("Phiên bản / Version", "1.0 — Baseline Tháng 0" if vi else "1.0 — Month 0 Baseline"),
        ("Ngày hiệu lực / Effective Date", "2026-11-28"),
        ("Tác giả / Author", "KaitoDeus"),
        ("Nền tảng đích / Target", "Unity 2D (URP / C#) → WebGL Custom Domain (Brotli)"),
        ("Kho lưu trữ / Repository", "https://github.com/KaitoDeus/JoyChick95"),
        ("Chính sách đồng bộ / Sync Rule", "Tự động cập nhật hằng ngày cả SRS.md & docs/SRS.md sau mỗi task" if vi else "Synced daily across SRS.md & docs/SRS.md after every task"),
    ]
    tbl_meta = doc.add_table(rows=len(meta_rows), cols=2)
    tbl_meta.alignment = WD_TABLE_ALIGNMENT.CENTER
    set_table_borders(tbl_meta)
    for idx, (k, v) in enumerate(meta_rows):
        c0, c1 = tbl_meta.rows[idx].cells[0], tbl_meta.rows[idx].cells[1]
        c0.width = Inches(2.5)
        c1.width = Inches(4.2)
        set_cell_bg(c0, "F5F2EE")
        set_cell_bg(c1, "FFFFFF")
        set_cell_margins(c0, 65, 65, 100, 100)
        set_cell_margins(c1, 65, 65, 100, 100)
        p0 = c0.paragraphs[0]
        p0.paragraph_format.space_after = Pt(0)
        r0 = p0.add_run(k)
        r0.bold = True
        r0.font.name = FONT_FAMILY
        r0.font.size = Pt(9.5)
        p1 = c1.paragraphs[0]
        p1.paragraph_format.space_after = Pt(0)
        r1 = p1.add_run(v)
        r1.font.name = FONT_FAMILY
        r1.font.size = Pt(9.5)

    doc.add_page_break()

    # Body parsing: start cleanly from Section 1 (since Cover Page already holds Document Control)
    i = 0
    while i < len(lines) and not (lines[i].startswith("## 1.")):
        i += 1

    while i < len(lines):
        line = lines[i]
        stripped = line.strip()

        if not stripped or stripped == "---":
            i += 1
            continue

        if stripped.startswith("#### "):
            p = doc.add_paragraph()
            p.paragraph_format.space_before = Pt(10)
            p.paragraph_format.space_after = Pt(4)
            p.paragraph_format.keep_with_next = True
            r = p.add_run(stripped[5:].strip())
            r.bold = True
            r.font.name = FONT_FAMILY
            r.font.size = Pt(11.2)
            r.font.color.rgb = RGBColor(0x2D, 0x75, 0x6B)
            i += 1
            continue
        if stripped.startswith("### "):
            p = doc.add_paragraph()
            p.paragraph_format.space_before = Pt(12)
            p.paragraph_format.space_after = Pt(4)
            p.paragraph_format.keep_with_next = True
            r = p.add_run(stripped[4:].strip())
            r.bold = True
            r.font.name = FONT_FAMILY
            r.font.size = Pt(12.8)
            r.font.color.rgb = RGBColor(0xC9, 0x3B, 0x2B)
            i += 1
            continue
        if stripped.startswith("## "):
            p = doc.add_paragraph()
            p.paragraph_format.space_before = Pt(16)
            p.paragraph_format.space_after = Pt(6)
            p.paragraph_format.keep_with_next = True
            r = p.add_run(stripped[3:].strip())
            r.bold = True
            r.font.name = FONT_FAMILY
            r.font.size = Pt(15)
            r.font.color.rgb = RGBColor(0x2A, 0x1D, 0x1B)
            pBdr = parse_xml(f'<w:pBdr {nsdecls("w")}><w:bottom w:val="single" w:sz="8" w:space="4" w:color="C93B2B"/></w:pBdr>')
            p._p.get_or_add_pPr().append(pBdr)
            i += 1
            continue

        # Embedded Image
        img_m = re.match(r"^!\[([^\]]*)\]\(([^)]+)\)$", stripped)
        if img_m:
            alt, rel_path = img_m.group(1), img_m.group(2)
            img_file = (base_dir / rel_path).resolve()
            if img_file.exists():
                p_pic = doc.add_paragraph()
                p_pic.alignment = WD_ALIGN_PARAGRAPH.CENTER
                p_pic.paragraph_format.space_before = Pt(8)
                p_pic.paragraph_format.space_after = Pt(3)
                p_pic.paragraph_format.keep_with_next = True
                p_pic.add_run().add_picture(str(img_file), width=Inches(6.5))
                if alt:
                    p_cap = doc.add_paragraph()
                    p_cap.alignment = WD_ALIGN_PARAGRAPH.CENTER
                    p_cap.paragraph_format.space_after = Pt(10)
                    rc = p_cap.add_run(alt)
                    rc.italic = True
                    rc.font.name = FONT_FAMILY
                    rc.font.size = Pt(9.0)
                    rc.font.color.rgb = RGBColor(0x55, 0x55, 0x55)
            i += 1
            continue

        # Markdown Table
        if stripped.startswith("|"):
            table_lines = []
            while i < len(lines) and lines[i].strip().startswith("|"):
                table_lines.append(lines[i].strip())
                i += 1
            if len(table_lines) >= 2:
                headers = [c.strip() for c in table_lines[0].strip("|").split("|")]
                data_rows = []
                for tl in table_lines[2:]:
                    cols = [c.strip() for c in tl.strip("|").split("|")]
                    if len(cols) < len(headers):
                        cols += [""] * (len(headers) - len(cols))
                    data_rows.append(cols[:len(headers)])

                tbl = doc.add_table(rows=1 + len(data_rows), cols=len(headers))
                tbl.alignment = WD_TABLE_ALIGNMENT.CENTER
                set_table_borders(tbl)

                hdr_cells = tbl.rows[0].cells
                trPr = tbl.rows[0]._tr.get_or_add_trPr()
                trPr.append(OxmlElement("w:tblHeader"))
                for c_idx, h_text in enumerate(headers):
                    cell = hdr_cells[c_idx]
                    set_cell_bg(cell, "2A1D1B")
                    set_cell_margins(cell, 75, 75, 85, 85)
                    cell.vertical_alignment = WD_ALIGN_VERTICAL.CENTER
                    cp = cell.paragraphs[0]
                    cp.paragraph_format.space_after = Pt(0)
                    add_inline_formatted(cp, h_text, base_size=9.2, base_color=RGBColor(0xFF, 0xFF, 0xFF))
                    for r in cp.runs:
                        r.bold = True

                for r_idx, row_vals in enumerate(data_rows):
                    row_cells = tbl.rows[r_idx + 1].cells
                    bg = "F8F6F4" if r_idx % 2 == 1 else "FFFFFF"
                    for c_idx, val in enumerate(row_vals):
                        cell = row_cells[c_idx]
                        set_cell_bg(cell, bg)
                        set_cell_margins(cell, 60, 60, 85, 85)
                        cell.vertical_alignment = WD_ALIGN_VERTICAL.TOP
                        cp = cell.paragraphs[0]
                        cp.paragraph_format.space_after = Pt(0)
                        cp.paragraph_format.line_spacing = 1.15
                        add_inline_formatted(cp, val, base_size=9.0)

                sp = doc.add_paragraph()
                sp.paragraph_format.space_after = Pt(4)
            continue

        # Blockquote Callout
        if stripped.startswith(">"):
            quote_parts = []
            while i < len(lines) and lines[i].strip().startswith(">"):
                q = lines[i].strip().lstrip(">").strip()
                if q:
                    quote_parts.append(q)
                i += 1
            if quote_parts:
                tbl_q = doc.add_table(rows=1, cols=1)
                tbl_q.alignment = WD_TABLE_ALIGNMENT.CENTER
                cell = tbl_q.rows[0].cells[0]
                set_cell_bg(cell, "F8F6F4")
                set_cell_margins(cell, 85, 85, 130, 130)
                tcPr = cell._tc.get_or_add_tcPr()
                tcBorders = parse_xml(
                    f'<w:tcBorders {nsdecls("w")}>'
                    f'<w:left w:val="single" w:sz="20" w:space="0" w:color="C97B22"/>'
                    f'<w:top w:val="none"/><w:right w:val="none"/><w:bottom w:val="none"/>'
                    f'</w:tcBorders>'
                )
                tcPr.append(tcBorders)
                qp = cell.paragraphs[0]
                qp.paragraph_format.space_after = Pt(0)
                add_inline_formatted(qp, " ".join(quote_parts), base_size=9.5)
                sp = doc.add_paragraph()
                sp.paragraph_format.space_after = Pt(4)
            continue

        m_ul = re.match(r"^(\s*)[*-]\s+(.*)$", line)
        m_ol = re.match(r"^(\s*)(\d+)\.\s+(.*)$", line)
        if m_ul:
            indent_lvl = len(m_ul.group(1)) // 2
            p = doc.add_paragraph(style="List Bullet")
            p.paragraph_format.left_indent = Inches(0.25 + indent_lvl * 0.22)
            p.paragraph_format.space_after = Pt(3)
            add_inline_formatted(p, m_ul.group(2), base_size=10.0)
            i += 1
            continue
        if m_ol:
            indent_lvl = len(m_ol.group(1)) // 2
            p = doc.add_paragraph(style="List Number")
            p.paragraph_format.left_indent = Inches(0.25 + indent_lvl * 0.22)
            p.paragraph_format.space_after = Pt(3)
            add_inline_formatted(p, m_ol.group(3), base_size=10.0)
            i += 1
            continue

        if stripped.startswith("$$") and stripped.endswith("$$"):
            formula = stripped.strip("$").replace(r"\text{", "").replace("}", "").replace(r"\rightarrow", "→").replace(r"\&", "&")
            p = doc.add_paragraph()
            p.alignment = WD_ALIGN_PARAGRAPH.CENTER
            p.paragraph_format.space_before = Pt(6)
            p.paragraph_format.space_after = Pt(8)
            r = p.add_run(formula)
            r.bold = True
            r.font.name = FONT_FAMILY
            r.font.size = Pt(10.5)
            r.font.color.rgb = RGBColor(0x2D, 0x75, 0x6B)
            i += 1
            continue

        p = doc.add_paragraph()
        p.paragraph_format.space_after = Pt(5)
        p.paragraph_format.line_spacing = 1.18
        add_inline_formatted(p, stripped, base_size=10.2)
        i += 1

    DOCS_DIR.mkdir(parents=True, exist_ok=True)
    doc.save(str(docx_path))


if __name__ == "__main__":
    generate_all_diagrams()
    print(f"Generated StarUML diagrams in {DIAG_DIR_EN} and {DIAG_DIR_VI} using '{FONT_FAMILY}'")
    en_md = ROOT / "SRS.md"
    vi_md = DOCS_DIR / "SRS.md"
    if en_md.exists():
        md_to_docx(en_md, DOCS_DIR / "JoyChick95_SRS_EN.docx", "en")
        print("Exported docs/JoyChick95_SRS_EN.docx")
    if vi_md.exists():
        md_to_docx(vi_md, DOCS_DIR / "JoyChick95_SRS_VI.docx", "vi")
        print("Exported docs/JoyChick95_SRS_VI.docx")
