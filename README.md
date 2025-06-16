To set up an ASP.NET project from GitHub, follow these steps:

1️⃣ Clone the Repository
Open Visual Studio Code or Visual Studio (whichever you're using).

Open a terminal and run:

bash
https://github.com/Abdelrahman3300/graduation.git
cd graduation
If using Visual Studio, go to File > Open > Open Project/Solution, then select the .sln file.

2️⃣ Restore Dependencies
Run the following command in the project directory:

bash
dotnet restore
This ensures all dependencies are installed.

3️⃣ Build the Project
bash
dotnet build
Make sure there are no errors before running it.

4️⃣ Run the Project Locally
bash
dotnet run
Then, visit http://localhost:5000 (or the default URL) in your browser.

5️⃣ Configuring SQL Server (If Needed)
If your project includes SQL Server, check appsettings.json and update the connection string if necessary.
