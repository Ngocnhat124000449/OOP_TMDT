from pathlib import Path

from docx import Document
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.shared import Inches, Pt


base = Path(r"C:\Users\nguye\Desktop\Learn\OOP_HomeWork\OOP_MasterAlone_WPF_Upgrade")
docx_path = next(Path.home().joinpath("Desktop").glob("Template*.docx"))
shots = base / "report_screenshots"

images = [
    (shots / "report-01-giao-dien-chinh.png", "Hình 4.1. Giao diện danh mục sản phẩm và thông tin giao hàng.", 6.2),
    (shots / "report-02-don-hang.png", "Hình 4.2. Trạng thái đơn hàng sau khi thêm sản phẩm và tính tổng thanh toán.", 3.5),
    (shots / "report-03-hoa-don-pdf.png", "Hình 4.3. Hóa đơn thương mại điện tử được xuất từ hệ thống.", 4.6),
]

doc = Document(docx_path)

target = None
for paragraph in doc.paragraphs:
    if "[Chèn ảnh giao diện chính tại đây]" in paragraph.text:
        target = paragraph
        break

if target is None:
    raise SystemExit("Image placeholder not found. The report may already contain images.")

target.clear()
target.alignment = WD_ALIGN_PARAGRAPH.CENTER
target.add_run().add_picture(str(images[0][0]), width=Inches(images[0][2]))
caption = doc.add_paragraph(images[0][1])
caption.alignment = WD_ALIGN_PARAGRAPH.CENTER
caption.runs[0].italic = True
caption.runs[0].font.size = Pt(10)
target._p.addnext(caption._p)
anchor = caption

for image_path, caption_text, width in images[1:]:
    image_paragraph = doc.add_paragraph()
    image_paragraph.alignment = WD_ALIGN_PARAGRAPH.CENTER
    image_paragraph.add_run().add_picture(str(image_path), width=Inches(width))
    caption = doc.add_paragraph(caption_text)
    caption.alignment = WD_ALIGN_PARAGRAPH.CENTER
    caption.runs[0].italic = True
    caption.runs[0].font.size = Pt(10)

    anchor._p.addnext(image_paragraph._p)
    image_paragraph._p.addnext(caption._p)
    anchor = caption

doc.save(docx_path)
print(docx_path)
