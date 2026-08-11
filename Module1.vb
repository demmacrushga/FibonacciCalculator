Imports System

Module Module1
    Sub Main()
        Console.Write("Enter the term position (N): ")
        Dim input As String = Console.ReadLine()
        Dim n As Integer

        ' Validate user input
        If Integer.TryParse(input, n) AndAlso n >= 0 Then
            Console.WriteLine($"
Fibonacci Sequence up to term F({n}):")
            GenerateFibonacci(n)
        Else
            Console.WriteLine("Invalid input. Please enter a non-negative integer.")
        End If

        Console.WriteLine("
Press Enter to exit...")
        Console.ReadLine()
    End Sub

    Sub GenerateFibonacci(n As Integer)
        ' Case N = 0
        If n = 0 Then
            Console.WriteLine("F(0) = 0")
            Return
        End If

        ' First two terms F0 and F1
        Dim first As Long = 0
        Dim second As Long = 1

        Console.Write($"{first}, {second}")

        ' Calculate remaining terms iteratively from 2 up to N
        For i As Integer = 2 To n
            Dim nextTerm As Long = first + second
            Console.Write($", {nextTerm}")

            ' Shift variables for next iteration
            first = second
            second = nextTerm
        Next

        Console.WriteLine()
    End Sub
End Module