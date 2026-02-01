# 🔢 Number Conversion App (C#)

A simple console-based C# application that allows users to convert numbers between Decimal and Binary.  
This project is created to practice number systems, loops, methods, and input validation in C#.

---

## ✨ Features

- Convert Decimal to Binary
- Convert Binary to Decimal
- Menu-driven console application
- Input validation for menu and binary values
- Runs continuously until the user exits

---

## 🛠️ Technologies Used

- Language: C#
- Application Type: Console Application
- Framework: .NET
- IDE: Visual Studio / VS Code

---

## 📂 Project Structure

SampleApp  
│  
├── Program.cs  
└── README.md  

---

## ▶️ How to Run the Program

1. Open the project in Visual Studio or VS Code
2. Build and run the project
3. Follow the on-screen menu instructions

---

## 📋 Menu Options

=== Number Conversion App ===  
1. Convert Decimal to Binary  
2. Convert Binary to Decimal  
3. Exit  

---

## 🔄 Conversion Logic

### Decimal to Binary
- The decimal number is repeatedly divided by 2
- The remainders are collected
- The remainders are read in reverse order to form the binary number

### Binary to Decimal
- The binary number is read from left to right
- The current result is multiplied by 2
- The current binary digit (0 or 1) is added

---

## 🧪 Sample Output

=== Number Conversion App ===  
1. Convert Decimal to Binary  
2. Convert Binary to Decimal  
3. Exit  
Select an option (1-3): 1  

Enter a decimal number: 10  
Binary: 1010  

Select an option (1-3): 2  
Enter a binary number: 1010  
Decimal: 10  

---

## ⚠️ Input Validation

- Ensures menu input is a valid number
- Ensures binary input contains only 0 and 1
- Prevents unexpected program crashes

---

## 🚀 Future Enhancements

- Add Octal to Decimal conversion
- Add Hexadecimal to Decimal conversion
- Support negative numbers
- Store conversion history
- Improve console UI

---

## 📚 Learning Outcomes

This project helps in understanding:
- Number systems (Binary and Decimal)
- Character to integer conversion ('0' → 48)
- Loops and conditionals
- Method-based program structure
- Console input handling in C#

---

## 👨‍💻 Author

Adikdyuti Barman  
BCA Student | Learning Computer Science Fundamentals

---

## 📄 License

This project is open-source and intended for educational purposes.
