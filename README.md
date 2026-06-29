# LGBS Public Auction Scraper

A high-performance **C# Selenium WebDriver** scraper built to automate the extraction of public property auction data from the LGBS Tax Sales portal.

This project demonstrates the ability to navigate complex JavaScript-driven web applications, interact with dynamic filters, paginate through thousands of records, open modal dialogs, and extract structured datasets into strongly typed C# objects.

---

## Features

* Automated navigation of an Angular-based web application
* Iterates through every available county
* Cycles through every auction date
* Handles multi-page result sets
* Opens and scrapes property detail modals
* Extracts detailed property and auction information
* Stores all scraped data in strongly typed C# models
* Console-based execution with progress output
* Built using Selenium WebDriver and ChromeDriver

---

## Technologies

* C#
* .NET
* Selenium WebDriver
* ChromeDriver
* LINQ
* Object-Oriented Programming

---

## Data Collected

Each property record includes information such as:

* County
* State
* Property Address
* Sale Type
* Sale Date
* Account Number
* Sale Number
* Cause Number
* Court Number
* Precinct
* Case Style
* Judgment Date
* Property Type
* Legal Description
* Estimated Minimum Bid
* Adjudged Value
* School District
* Status
* Sale Notes
* Date Captured

---

## Project Structure

```text
Program.cs
Record.cs
```

* **Program.cs** contains the complete scraping workflow including navigation, filtering, pagination, and data extraction.
* **Record.cs** defines the strongly typed model used to store each scraped property.

---

## What This Project Demonstrates

This repository showcases practical web scraping techniques frequently required for real-world data extraction projects, including:

* Dynamic DOM interaction
* JavaScript-heavy website automation
* Nested filter navigation
* Pagination handling
* Modal dialog scraping
* Structured data modeling
* Robust Selenium automation patterns

---

## Disclaimer

This project is intended solely as a demonstration of Selenium automation and publicly accessible data extraction techniques. Users are responsible for ensuring their use complies with the target website's terms of service and all applicable laws and regulations.

---

## Author

Developed as part of a professional portfolio showcasing advanced C# Selenium automation and large-scale public data extraction.
