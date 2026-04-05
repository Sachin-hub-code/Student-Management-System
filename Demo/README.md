# Student Management API

## Setup
1. Clone repo
2. Update connection string
3. Run:
   dotnet ef database update
4. Run project:
   dotnet run

## Features
- JWT Authentication
- CRUD Student APIs
- Layered Architecture
- Global Exception Handling
- Swagger UI

## Endpoints
- POST /api/auth/login
- GET /api/student
- POST /api/student
- PUT /api/student/{id}
- DELETE /api/student/{id}



//Add Student

curl -X 'POST' \
  'https://localhost:7153/api/Student' \
  -H 'accept: */*' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoiRGVtb1VzZXIiLCJleHAiOjE3NzUzNTcyMjUsImlzcyI6IlN0dWRlbnRBUEkifQ.nvyAsUZgDKyLbnu5yaY8D7im9gczNWSLTQ1uOP3bPn0' \
  -H 'Content-Type: application/json' \
  -d '{
  "id": 0,
  "name": "Testing",
  "email": "testing@gmail.com",
  "age": 22,
  "course": "BCA",
  "createdDate": "2026-04-05T01:49:44.574Z"
}'


	
Response body
{
  "id": 2,
  "name": "Testing",
  "email": "testing@gmail.com",
  "age": 22,
  "course": "BCA",
  "createdDate": "2026-04-05T01:49:44.574Z"
}


// Get Student
curl -X 'GET' \
  'https://localhost:7153/api/Student' \
  -H 'accept: */*' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoiRGVtb1VzZXIiLCJleHAiOjE3NzUzNTcyMjUsImlzcyI6IlN0dWRlbnRBUEkifQ.nvyAsUZgDKyLbnu5yaY8D7im9gczNWSLTQ1uOP3bPn0'

	
Response body
[
  {
    "id": 1,
    "name": "Sachin",
    "email": "sachin@gmail.com",
    "age": 21,
    "course": "B tech",
    "createdDate": "2026-04-04T16:14:30.129"
  },
  {
    "id": 2,
    "name": "Test Updated",
    "email": "testing@gmail.com",
    "age": 22,
    "course": "BCA",
    "createdDate": "2026-04-05T01:49:44.574"
  }
]



// Edit Student
curl -X 'PUT' \
  'https://localhost:7153/api/Student/2' \
  -H 'accept: */*' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoiRGVtb1VzZXIiLCJleHAiOjE3NzUzNTcyMjUsImlzcyI6IlN0dWRlbnRBUEkifQ.nvyAsUZgDKyLbnu5yaY8D7im9gczNWSLTQ1uOP3bPn0' \
  -H 'Content-Type: application/json' \
  -d '
{
  "id": 2,
  "name": "Test Updated",
  "email": "testing@gmail.com",
  "age": 22,
  "course": "BCA",
  "createdDate": "2026-04-05T01:49:44.574Z"
}'

Response body
Updated successfully


// Delete Student 
curl -X 'DELETE' \
  'https://localhost:7153/api/Student/2' \
  -H 'accept: */*' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoiRGVtb1VzZXIiLCJleHAiOjE3NzUzNTcyMjUsImlzcyI6IlN0dWRlbnRBUEkifQ.nvyAsUZgDKyLbnu5yaY8D7im9gczNWSLTQ1uOP3bPn0'
  
  	
Response body
Deleted successfully