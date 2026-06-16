using System;


//How to Initlize the multiple array of classes and how to pass those into the method
//Impartence of the public keyword

// Class representing an PDF file with its details


/*
 *  If you use Public to any member in the class then we can access that member out side of the calss
 */

class PDFFile
{
    public string filename; // Here public  with filename is for making the field accessible from outside the class
    public string filelocation; // Here public  with filelocation is for making the field accessible from outside the class
    public string filesize; // Here public with filesize is for making the field accessible from outside the class
    public string createddate; // Here public with createDdate for making the field accessible from outside the class
}

class PDFFilesSystem
{
    // Method to show the length of the file names array
    public void ShowPDFFileNamesLength(string[] fileNames)
    {
        Console.WriteLine(fileNames.Length);
    }

    // Method to print every file name in the array
    public void PrintEveryPDFFileName(string[] fileNames)
    {
        foreach (string fileName in fileNames)
        {
            Console.WriteLine($"file name is : {fileName}");
        }
    }

    // Method to print details of every PDF file in the array
    public void PrintEveryPDFFileDetails(PDFFile[] files)
    {
        foreach (PDFFile file in files)
        {
            Console.WriteLine($"File name is {file.filename}, " +
                              $"file location is {file.filelocation}, " +
                              $"file size is {file.filesize}, " +
                              $"file created date is {file.createddate}");
        }
    }

    // Method to get the first PDF file from the array
    
    public PDFFile getFirstPDF(PDFFile[] files) //files are 3
    {
        return files[0]; // Picking the 0th index of the files means march related creditcardstatement
    }

    // Method to get all PDF files from the array
    public PDFFile[] getAllPDFFiles(PDFFile[] files)
    {
        return files;
    }
}

class PDFProgram
{
    static void Main()
    {
        PDFFilesSystem pdfFile = new PDFFilesSystem();
        string[] fileNames = { "PDFFile1.pdf", "PDFFile2.pdf", "PDFFile3.pdf" };

        // Pass fileNames to show the length of the array
        pdfFile.ShowPDFFileNamesLength(fileNames);

        // Pass fileNames to print each file name
        pdfFile.PrintEveryPDFFileName(fileNames);

        // Assign values to an PDFFile object in a single statement
        PDFFile CrediCreditcardstatmentMarch = new PDFFile()
        {
            filename = "CreditcardstatmentMarch.pdf",
            createddate = "Mar-01-2024",
            filesize = "5kb",
            filelocation = @"C:/Downloads"
        };

        // Assign values to an PDFFile object in a single statement
        PDFFile CrediCreditcardstatmentApril = new PDFFile()
        {
            filename = "CreditcardstatmentApril.pdf",
            createddate = "April-01-2024",
            filesize = "4kb",
            filelocation = @"C:/Downloads"
        };

        // Assign values to an PDFFile object in a single statement
        PDFFile CrediCreditcardstatmentMay = new PDFFile()
        {
            filename = "CreditcardstatmentMay.pdf",
            createddate = "May-01-2024",
            filesize = "5kb",
            filelocation = @"C:/Downloads"
        };

        //PDFFile[] pdffilesList1 = new PDFFile[] {
        //    CrediCreditcardstatmentMarch ,
        //    CrediCreditcardstatmentApril ,
        //    CrediCreditcardstatmentMay
        //        };

        // Create an array of multiple PDFFile objects
        PDFFile[] pdffilesList = new PDFFile[] {
                    new PDFFile {
                        filename = "CreditcardstatmentMarch.pdf",
                        createddate = "Mar-01-2024",
                        filesize = "3kb",
                        filelocation = @"C:/Downloads"
                    },
                    new PDFFile {
                        filename = "CreditcardstatmentApril.pdf",
                        createddate = "April-01-2024",
                        filesize = "4kb",
                        filelocation = @"C:/Downloads"
                    },
                    new PDFFile {
                        filename = "CreditcardstatmentMay.pdf",
                        createddate = "May-01-2024",
                        filesize = "5kb",
                        filelocation = @"C:/Downloads"
                    },
                };

        // Pass the array of PDFFile objects to print their details
        pdfFile.PrintEveryPDFFileDetails(pdffilesList);

        // Get the first PDFFile object from the array
        PDFFile pdfFile1 = pdfFile.getFirstPDF(pdffilesList);

        // Get all PDFFile objects from the array
        PDFFile[] allPDFFilesList = pdfFile.getAllPDFFiles(pdffilesList);

        Console.ReadLine();
    }
}
