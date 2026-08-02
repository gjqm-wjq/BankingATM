# Banking ATM System

![Banking ATM Main Screen](BankingATM.png)

## Project Overview

This project is a Banking ATM application developed using C# Windows Forms and MySQL.

The application allows customers to log in securely and perform common banking transactions through an ATM-style interface.

## Features

- Six-digit customer PIN login
- Incorrect PIN attempt detection
- Temporary login lock after repeated incorrect attempts
- Account balance enquiry
- Cash deposit
- Cash withdrawal
- Insufficient balance detection
- Customer PIN change
- Customer profile display
- Birthday greeting and birthday song
- Text-to-speech instructions
- Bank management access using reserved administrative PINs
- Access to customer records through the bank management page
- Database query execution with DELETE confirmation

## Technologies Used

- C#
- Windows Forms
- MySQL
- MySql.Data
- System.Speech

## Main Pages

- ATM Welcome Page
- Login Page
- Transaction Page
- Balance Page
- Deposit Page
- Withdrawal Page
- PIN Change Page
- Customer Profile Page
- Bank Management Page

## Database

The application connects to the `abcBANK` MySQL database and uses the `customers` table to store customer information and account balances.

Database passwords and other private credentials should be configured locally and should not be published publicly.

## Developer

**Goh Jin Quan Marcus**  
Student ID: **254445Q**  
Class: **E3-07**