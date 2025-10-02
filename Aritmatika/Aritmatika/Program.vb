Imports System

Module Program
    Sub Main(args As String())
        Dim angka1 As Double
        Dim angka2 As Double
        Dim tambah As Double
        Dim kali As Double
        Dim bagi As Double
        Dim modul As Double

        Console.Write("Masukan angka pertama:")
        angka1 = Convert.ToDouble(Console.ReadLine())
        Console.Write("Masukan angka kedua:")
        angka2 = Convert.ToDouble(Console.ReadLine())

        tambah = Math.Abs(angka1 + angka2)
        kali = Math.Abs(angka1 * angka2)

        If angka2 <> 0 Then
            bagi = Math.Abs(angka1 / angka2)
            modul = Math.Abs(angka1 Mod angka2)
        Else
            bagi = "Tidak terdefinisi (pembagian dengan nol)"
            modul = "Tidak terdefinisi (modulus dengan nol)"
        End If

        Console.WriteLine(vbCrLf & "=== Hasil Aritmatika ===")
        Console.WriteLine("Hasil Penjumlahan: " & tambah)
        Console.WriteLine("Hasil Perkalian: " & kali)
        Console.WriteLine("Hasil Pembagian: " & bagi)
        Console.WriteLine("Hasil Modulus: " & modul)

        Console.WriteLine(vbCrLf & "Tekan Enter untuk keluar...")
        Console.ReadLine()

    End Sub
End Module
