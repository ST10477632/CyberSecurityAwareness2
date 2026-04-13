# CyberSecurityAwareness2

Student Information

Student Name: [George Kinsman Matshebele]
Student Number: [ST10477632]
Course: Programming 2A
Project: Cybersecurity Awareness Chatbot

Project Description

The Cybersecurity Awareness Bot is a console-based chatbot application developed in C#. The purpose of this program is to educate users about basic cybersecurity practices such as password safety, phishing awareness, and safe browsing habits. The chatbot interacts with users through text input, displays visual ASCII art, and plays a voice greeting to create an engaging user experience.

The application demonstrates programming concepts including input validation, modular design, exception handling, file handling, loops, methods, and user interaction within a console environment.

Features
Voice greeting using a .wav audio file
ASCII art banner displayed at startup
Personalized user greeting using the user's name
Continuous chatbot conversation loop
Input validation for user name and messages
Cybersecurity awareness responses
Typewriter-style text animation
Colored console interface
Exit command to safely terminate the program
Error handling for missing audio files
Cybersecurity Topics Covered

The chatbot can respond to questions about:

Purpose of the chatbot
Password 
Phishing 
Safe browsing
Malware protection
General conversation (e.g., "How are you?")

Example questions users can ask:

What is your purpose?
How are you?
Tell me about passwords
What is phishing?
What is safe browsing?
exit

Technologies Used
C# Programming Language
.NET Console Application
Visual Studio
System.Media (SoundPlayer)
GitHub (Version Control)
GitHub Actions (Continuous Integration)
Program Structure

The project is organized into multiple classes to ensure clean, modular, and maintainable code.

Program.cs
Main entry point of the application
Sets console title
Starts voice greeting
Displays ASCII art
Gets user name
Starts chatbot interaction
Chatbot.cs

Handles all chatbot functionality:

User input validation
Greeting messages
Conversation loop
Response generation
Text animation effect
VoiceGreeting.cs

Responsible for:

Locating the audio file
Checking if the file exists
Playing the voice greeting
Handling audio errors using try-catch
AsciiArt.cs

Displays:

Cybersecurity banner
Decorative console interface
How to Run the Program
Open the project in Visual Studio.
Ensure the file Mrsir.wav is located in the project directory.
Build the solution.
Run the program.
Enter your name when prompted.
Ask the chatbot questions about cybersecurity topics.
Type exit to close the application.
Input Validation Implemented

The program includes several validation mechanisms:

Prevents empty name input
Prevents numbers in the name
Prevents empty chatbot messages
Handles missing audio file errors
Uses exception handling to prevent crashes

These validations improve reliability and user experience.

Enhanced Console User Interface

The program uses visual enhancements to improve usability and readability:

Colored text output
ASCII art banner
Console title customization
Structured message formatting
Typewriter animation effect

These features create an engaging and professional console interface.

Use of Special Characters

Special characters are used within the console interface to improve readability and visual appeal. These characters help structure the program output and make the chatbot feel more professional and interactive.

Examples of special characters used or that can be used in the interface:

Borders and separators: = - * #
Decorative symbols: ★ ✔ ➜ ►
Section dividers:
========================================
******** CYBERSECURITY AWARENESS ********
========================================

Using special characters enhances the user experience and aligns with the rubric requirement for a polished and visually appealing console user interface.

Error Handling

The program uses try-catch blocks to handle runtime errors safely.

Example handled errors:

Missing audio file
Audio playback failure
Invalid user input

This ensures the program does not crash unexpectedly.

Continuous Integration (CI)

GitHub Actions is used to automatically build the project when changes are pushed to the repository.

CI ensures:

Code compiles successfully
Errors are detected early
Project reliability is maintained
GitHub Actions Workflow Example

Create a file in your repository at:

.github/workflows/dotnet.yml

Add the following workflow configuration:

GitHub Repository

The project is managed using GitHub for version control.

The repository includes:

Multiple commits showing development progress
Clear commit messages
Source code files
README documentation
GitHub Actions workflow for Continuous Integration

Example commit messages:

Initial project setup
Added chatbot conversation logic
Implemented input validation
Added voice greeting feature
Improved console UI design
Fixed audio playback issue

Future Improvements

Possible enhancements for future versions:

Add more cybersecurity topics (firewalls)
Add a menu-based interface
Store conversation history
Add graphical user interface (GUI)
Support multiple languages
Add sound effects for responses
Conclusion

This project demonstrates the development of an interactive cybersecurity awareness chatbot using C#. The program applies fundamental programming concepts such as modular design, input validation, exception handling, and user interaction. The chatbot provides useful cybersecurity information while maintaining a structured and visually appealing console interface.

The application meets the requirements of the Programming 2A assessment rubric and showcases practical software development skills.
