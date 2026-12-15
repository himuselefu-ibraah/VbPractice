Imports System
Module Chris
    Sub Main()
        Dim day As Integer

        Console.WriteLine("Enter a number between 1 and 7:")
        day = Convert.ToInt32(Console.ReadLine())

        Select Case day
            Case 1
                Console.WriteLine("Monday")
            Case 2
                Console.WriteLine("Tuesday")
            Case 3
                Console.WriteLine("Wednesday")
            Case 4
                Console.WriteLine("Thursday")
            Case 5
                Console.WriteLine("Friday")
            Case 6
                Console.WriteLine("Saturday")
            Case 7
                Console.WriteLine("Sunday")
            Case Else
                Console.WriteLine("Invalid input. Please enter a number between 1 and 7.")
                Console.ReadKey()

        End Select
    End Sub
End Module