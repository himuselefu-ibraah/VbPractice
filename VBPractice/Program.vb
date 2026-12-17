Imports System
'Encapsulation in Visual Basic
'Encapsulation is the process of hiding internal data of a class and controlling how the data is accessed or modified
'Visual Basic Provides Access modifies
'Public can be accessed from outside the class
'Private can only be accessed inside the class
'Protected Accessible inside the class and its derived class

Public Class BankAccount

    'Private variable
    Private balance As Double = 1000

    'Public Method To Check Balance
    Public Sub DisplayBalance()
        Console.WriteLine("Current balance:" & balance)
    End Sub
    'Public method to deposit money
    Public Sub Deposit(ByVal amount As Double)
        If amount > 0 Then
            balance = balance + amount
            Console.WriteLine("Deposit Successful")
        Else
            Console.WriteLine("Invalid Deposit amount")
        End If
    End Sub

End Class

Module Chris
    Sub Main()
        Dim account1 As New BankAccount()
        account1.DisplayBalance()
        account1.Deposit(500)


        Console.ReadKey()

    End Sub
End Module




















