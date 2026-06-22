```bash
sudo pacman -S aspnet-runtime
dotnet new gitignore
dotnet new sln
# dotnet new webapi --use-controllers -o src/Backend
dotnet new web -s src/Backend
dotnet sln add src/Backend/Backend.csproj

cd src/Backend
donet add package Microsoft.EntityFrameworkCore.Sqlite 
donet add package Microsoft.EntityFrameworkCore.Design

dotnet tool install --global dotnet-ef
# verfify using
dotnet ef

dotnet ef migrations add InitialCreate
dotnet ef database update

dotnet add package Swashbuckle.AspNetCore

# For the React web front end (inside the src directory)
npm create vite@latest
# Choose name: client
# Select the React framework
# Select Javascript
cd client
npm install
npm run dev

npm install tailwindcss @tailwindcss/vite
npm install lucide-react
npm install react-router-dom
npm install react-hook-form
npm install react-hot-toast
npm install axios
```
