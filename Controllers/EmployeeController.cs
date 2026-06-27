using CRUD.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using iText.Kernel.Colors;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.IO.Image;
using iText.Layout.Properties;
using iText.Kernel.Events;
using ClosedXML.Excel;

using System.IO;
    
namespace CRUD.Controllers
        {
            public class EmployeeController : Controller
            {
                private readonly EmployeeDBcontext _Db;
                private readonly IWebHostEnvironment _env;
                public EmployeeController(EmployeeDBcontext context, IWebHostEnvironment env)
                {
                    this._Db = context;
                    this._env = env;
                }
        public IActionResult ExportToExcel()
        {
            var employees = _Db.Employees
                .Include(e => e.Attendances)
                .ToList();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Employees");

                // Header
                worksheet.Cell(1, 1).Value = "Name";
                worksheet.Cell(1, 2).Value = "Age";
                worksheet.Cell(1, 3).Value = "Gender";
                worksheet.Cell(1, 4).Value = "Designation";
                worksheet.Cell(1, 5).Value = "Salary";
                worksheet.Cell(1, 6).Value = "Date Of Joining";
                worksheet.Cell(1, 7).Value = "Present";
                worksheet.Cell(1, 8).Value = "Absent";

                int row = 2;

                foreach (var emp in employees)
                {
                    int present = emp.Attendances?
                        .Count(a => a.Status == "Present") ?? 0;

                    int absent = emp.Attendances?
                        .Count(a => a.Status == "Absent") ?? 0;

                    worksheet.Cell(row, 1).Value = emp.Emp_Name;
                    worksheet.Cell(row, 2).Value = emp.Emp_Age;
                    worksheet.Cell(row, 3).Value = emp.Emp_Gender;
                    worksheet.Cell(row, 4).Value = emp.Emp_Designation;
                    worksheet.Cell(row, 5).Value = emp.Emp_Salery;
                    worksheet.Cell(row, 6).Value = emp.Emp_DOJ.ToString("dd-MMM-yyyy");
                    worksheet.Cell(row, 7).Value = present;
                    worksheet.Cell(row, 8).Value = absent;

                    row++;
                }

                worksheet.Columns().AdjustToContents();

                using (MemoryStream stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);

                    return File(
                        stream.ToArray(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "EmployeeReport.xlsx"
                    );
                }
            }
        }
        public IActionResult ExportToPdf()
        {
            var employees = _Db.Employees
                .Include(e => e.Attendances).ToList();
            using (MemoryStream stream = new MemoryStream())
            {
                PdfWriter writer = new PdfWriter(stream);
                PdfDocument pdf = new PdfDocument(writer);
                Document document = new Document(pdf);
                document.SetMargins(150, 20, 60, 20);
                pdf.AddEventHandler(
PdfDocumentEvent.START_PAGE,
new HeaderHandler(_env.WebRootPath)
);

                pdf.AddEventHandler(
       PdfDocumentEvent.END_PAGE,
       new FooterHandler()
   );   
               
 

                // SUMMARY BOX
                Table summaryTable = new Table(3);
                summaryTable.UseAllAvailableWidth();
               
               

                summaryTable.AddCell(
                    new Cell()
                    .Add(
                        new Paragraph(
                            $"TOTAL EMPLOYEES\n{employees.Count}"
                        )
                    )
                    .SetTextAlignment(TextAlignment.CENTER)
                );

                summaryTable.AddCell(
                    new Cell()
                    .Add(
                        new Paragraph(
                            $"DEPARTMENTS\n{employees.Select(x => x.Emp_Designation).Distinct().Count()}"
                        )
                    )
                    .SetTextAlignment(TextAlignment.CENTER)
                );

                summaryTable.AddCell(
                    new Cell()
                    .Add(
                        new Paragraph(
                            $"TOTAL SALARY\n₹ {employees.Sum(x => x.Emp_Salery):N0}"
                        )
                    )
                    .SetTextAlignment(TextAlignment.CENTER)
                );

                document.Add(summaryTable);

                document.Add(new Paragraph(" "));
                document.Add(
                    new Paragraph("EMPLOYEE DETAILS")
                    .SetFontSize(14)
                    .SetFontColor(ColorConstants.RED)
                );
                document.Add(new Paragraph(" "));

                // MAIN TABLE
                Table table = new Table(7);
                table.UseAllAvailableWidth();
                table.SetTextAlignment(TextAlignment.CENTER);
                table.AddHeaderCell(
                    new Cell()
                    .Add(new Paragraph("Name"))
                    .SetBackgroundColor(ColorConstants.BLUE)
                    .SetFontColor(ColorConstants.WHITE)
                    .SetTextAlignment(TextAlignment.CENTER)
                );

                table.AddHeaderCell(
                    new Cell()
                    .Add(new Paragraph("Age"))
                    .SetBackgroundColor(ColorConstants.BLUE)
                    .SetFontColor(ColorConstants.WHITE)
                    .SetTextAlignment(TextAlignment.CENTER)
                );

                table.AddHeaderCell(
                    new Cell()
                    .Add(new Paragraph("Gender"))
                    .SetBackgroundColor(ColorConstants.BLUE)
                    .SetFontColor(ColorConstants.WHITE)
                    .SetTextAlignment(TextAlignment.CENTER)
                );

                table.AddHeaderCell(
                    new Cell()
                    .Add(new Paragraph("Designation"))
                    .SetBackgroundColor(ColorConstants.BLUE)
                    .SetFontColor(ColorConstants.WHITE)
                    .SetTextAlignment(TextAlignment.CENTER)
                );

                table.AddHeaderCell(
                    new Cell()
                    .Add(new Paragraph("Salary"))
                    .SetBackgroundColor(ColorConstants.BLUE)
                    .SetFontColor(ColorConstants.WHITE)
                    .SetTextAlignment(TextAlignment.CENTER)
                );

                table.AddHeaderCell(
                    new Cell()
                    .Add(new Paragraph("Date Of Joining"))
                    .SetBackgroundColor(ColorConstants.BLUE)
                    .SetFontColor(ColorConstants.WHITE)
                    .SetTextAlignment(TextAlignment.CENTER)
                );

                table.AddHeaderCell(
                    new Cell()
                    .Add(new Paragraph("Attendance"))
                    .SetBackgroundColor(ColorConstants.BLUE)
                    .SetFontColor(ColorConstants.WHITE)
                    .SetTextAlignment(TextAlignment.CENTER)
                );

                    foreach (var emp in employees)
                    {
                        int present = emp.Attendances?
                            .Count(a => a.Status == "Present") ?? 0;

                        int absent = emp.Attendances?
                            .Count(a => a.Status == "Absent") ?? 0;

                        table.AddCell(
                            new Cell()
                             .SetTextAlignment(TextAlignment.CENTER)
            .SetVerticalAlignment(VerticalAlignment.MIDDLE)
                            .Add(new Paragraph(emp.Emp_Name))
                             .SetTextAlignment(TextAlignment.CENTER)

                        );

                    table.AddCell(
                        new Cell()
                        .Add(new Paragraph(emp.Emp_Age.ToString()))
                        .SetTextAlignment(TextAlignment.CENTER)
                    );

                    table.AddCell(
                        new Cell()
                        .Add(new Paragraph(emp.Emp_Gender))
                        .SetTextAlignment(TextAlignment.CENTER)
                    );

                    table.AddCell(
                        new Cell()
                        .Add(new Paragraph(emp.Emp_Designation))
                         .SetTextAlignment(TextAlignment.CENTER)
                    );

                    table.AddCell(
                        new Cell()
                        .Add(new Paragraph($"₹ {emp.Emp_Salery:N0}"))
                        .SetTextAlignment(TextAlignment.CENTER)
                    );

                    table.AddCell(
                        new Cell()
                        .Add(new Paragraph(
                            emp.Emp_DOJ.ToString("dd-MMM-yyyy")
                        ))
                        .SetTextAlignment(TextAlignment.CENTER)
                    );

                    table.AddCell(
                        new Cell()
                        .Add(
                            new Paragraph(
                                $"Present : {present}\nAbsent : {absent}"
                            )
                        )
                        .SetTextAlignment(TextAlignment.CENTER)
                    );
                }

                document.Add(table);

                document.Add(new Paragraph(" "));

                // FOOTER
             
                document.Close();

                Response.Headers.Append(
                    "Content-Disposition",
                    "inline; filename=EmployeeReport.pdf"
                );

                return File(
                    stream.ToArray(),
                    "application/pdf"
                );
            }
        }



        public async Task <IActionResult> Index(string search)
                {
            var employees = _Db.Employees
            .Include(e => e.Attendances)
            .AsQueryable();

            if (!string.IsNullOrEmpty(search))
                    {
                        employees = employees.Where(x =>
                        x.Emp_Name.Contains(search) ||
                        x.Emp_Age.ToString().Contains(search) ||
                        x.Emp_Designation.Contains(search));
                }
                ViewBag.Search = search;

                return View(await employees.ToListAsync());
            }
            public async Task<IActionResult> Create()
            {
                return View();
            }
            [HttpPost]
            public async Task<IActionResult> Create(Employee obj)
            {
                if (ModelState.IsValid)
                {
                    if (obj.ImageFile != null)
                    {
                        string folderPath = Path.Combine(_env.WebRootPath, "EmployeeImages");

                        if (!Directory.Exists(folderPath))
                        {
                            Directory.CreateDirectory(folderPath);
                        }
                    string originalFileName = Path.GetFileNameWithoutExtension(obj.ImageFile.FileName);
                    string extension = Path.GetExtension(obj.ImageFile.FileName);

                    string fileName = $"{originalFileName}_{new Random().Next(1000, 9999)}{extension}";

                    string filePath = Path.Combine(folderPath, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await obj.ImageFile.CopyToAsync(stream);
                        }

                        obj.ImagePath = fileName;
                    }

                    _Db.Add(obj);
                    await _Db.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Employee Added Successfully";

                    return RedirectToAction("Index");
                }

                return View(obj);
            }


            public async Task<IActionResult> Edit(int id)
            {
                var employee = await _Db.Employees.FindAsync(id);
                if (employee==null)
                {
                    return NotFound();
                }
                return View(employee);
            }
            [HttpPost]
            public async Task<IActionResult> Edit(int id, Employee obj)
            {
                if (id != obj.EMP_Id)
                {
                    return NotFound();
                }

                var employee = await _Db.Employees.FindAsync(id);

                if (employee == null)
                {
                    return NotFound();
                }

                employee.Emp_Name = obj.Emp_Name;
                employee.Emp_Age = obj.Emp_Age;
                employee.Emp_Gender = obj.Emp_Gender;
                employee.Emp_DOJ = obj.Emp_DOJ;
                employee.Emp_Designation = obj.Emp_Designation;
                employee.Emp_Salery = obj.Emp_Salery;

                if (obj.ImageFile != null)
                {
                    string folderPath = Path.Combine(_env.WebRootPath, "EmployeeImages");

                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    string originalFileName = Path.GetFileNameWithoutExtension(obj.ImageFile.FileName);
                    string extension = Path.GetExtension(obj.ImageFile.FileName);

                    string fileName = $"{originalFileName}_{new Random().Next(1000, 9999)}{extension}";

                    Console.WriteLine($"Saving image to: {fileName}"); // Debugging line

                    string filePath = Path.Combine(folderPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await obj.ImageFile.CopyToAsync(stream);
                    }

                    employee.ImagePath = fileName;
                }

                await _Db.SaveChangesAsync();

                TempData["SuccessMessage"] = "Employee Updated Successfully";

                return RedirectToAction("Index");

            }
        public async Task<IActionResult> Details(int id)
        {
            var employee = await _Db.Employees
                .Include(e => e.Attendances)
                .FirstOrDefaultAsync(e => e.EMP_Id == id);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }
        public async Task<IActionResult> Delete(int id)
            {
                var employee= await _Db.Employees.FindAsync(id);
                if (employee != null)
                {
                    _Db.Employees.Remove(employee);
                    await _Db.SaveChangesAsync();
                
                    TempData["SuccessMessage"] = "Employee List Update Succesfully";

                }
                else
                {
                    TempData["Errormessage"] = "Employee Not Found";
                }
                return RedirectToAction("Index");
            }
        }
   
    }
