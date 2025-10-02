Imports System
Imports System.Runtime.InteropServices.Marshalling

Module Program
    Sub Main(args As String())
        Dim nama As String
        Dim prodi As String
        Dim kampus As String
        Dim hobi As String


        Console.Write("Nama : ")
        nama = Console.ReadLine()
        Console.Write("Program Study : ")
        prodi = Console.ReadLine()
        Console.Write("Kampus : ")
        kampus = Console.ReadLine()
        Console.Write("Hobi : ")
        hobi = Console.ReadLine()


        Console.WriteLine("Halo, nama saya adalah " & nama)
        Console.WriteLine("Saya Kuliah pada jurusan " & prodi & " di " & kampus)
        Console.WriteLine("Saya memiliki hobi " & hobi)
        Console.ReadLine()
    End Sub
End Module
