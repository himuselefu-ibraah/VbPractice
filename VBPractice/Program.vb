Imports System
Module Chris
    Sub Main()
        Dim marks(4) As Integer
        Dim total As Integer = 0
        Dim highest As Integer

        Console.WriteLine("Enter Five Student Marks ")

        'collect marks
        For i As Integer = 0 To 4
            Console.WriteLine("Enter Mark for Student " & (i + 1) & ": ")
            marks(i) = Convert.ToInt32(Console.ReadLine())
            total = total + marks(i)
        Next

        'calculate average
        Dim average As Double = total / 5
        'find highest mark
        highest = marks(0)
        For i As Integer = 1 To 4
            If marks(i) > highest Then
                highest = marks(i)
            End If
        Next
        'Display results
        Console.WriteLine("The Total Marks is: " & total)
        Console.WriteLine("The Average Mark is: " & average)
        Console.WriteLine("The Highest Mark is: " & highest)
        Console.ReadKey()








    End Sub
End Module