
using System;

using PDFFileSystem;
using WordFileSystem;
using ExcelFileSystem;

namespace MainProgramSystem
{
    class MainProgram
    {
        public static void Main()
        {
            //Files which gives all names from the all the namespaces.

            PDFFileSystem.Jan_File pdffileName = new PDFFileSystem.Jan_File();
            Console.WriteLine("PdffileName" , pdffileName.FileName);
            //AnotherPDFFiles anotherPDFFiles = new AnotherPDFFiles();
            //Keep in mind we have to create the instance of the class for access the members

            WordFileSystem.Jan_File wordFileName = new WordFileSystem.Jan_File();
            Console.WriteLine("WordFileName", wordFileName.FileName);
            //AnotherWordFiles anotherWordFiles = new AnotherWordFiles();
            //Keep in mind we have to create the instance of the class for access the members

            ExcelFileSystem.Jan_File excelFileName = new ExcelFileSystem.Jan_File();
            Console.WriteLine("ExcelFileName", excelFileName.FileName);
            //AnotherExcelFiles anotherExcelFiles = new AnotherExcelFiles();
            //Keep in mind we have to create the instance of the class for access the members

           //Question : Cannot i call the members without create instance of the class ? If yes how to do that?


        }
    }
}
