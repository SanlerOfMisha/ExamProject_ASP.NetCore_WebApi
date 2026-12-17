# EFDIExample
  ASP.NET Core Web API
  Entity Framework Core
  Microsoft SQL Server
  ASP.NET Core Identity
  JWT Authentication and Authorization
  AutoMapper
  FluentValidation
  Serilog
  MediatR (Є збережений команда та запит, але не реалізовані)

# Архітектура
  Domain
  DLL
  BLL
  EFDIExample

# Функціонал
  Authentication and Authorization
    User registration
    User login
    JWT authentication
    Role and policy authorization
    protected API endpoints

# Movie Control
  Отримання published movies
  Add, update and delete movies
  Publish and unpublish movies
  Search and filter movies
  Movie comments

#Система підписок
Є три підписки: Free, Standard, Premium
-Функціонал subscription
  Перегляд усі доступні підписки
  підписання до платні підписки
  зміна підписок
  оновлення закінчевши підписки
  Перегляд своєї підписки та перегляд їх дати закінчення
  Філтрація фільми щодо доступу рівень підписки юзера
  Перевірка рівень доступу перед тим як повернути URL фільму

Ціна підписок регулюється у DLL->Context
При купівлі підписки з дієчею підпискою, до дати закінчення додається кількість днів скільки підписка пропонує 
Коли підписка закінчується, то у юзера залишається Free доступ 

## API Endpoints
# Subscriptions
  GET /api/Subscription/plans Отримання доступні підписки 
  GET /api/Subscription/mySubscription Отримання інформацію о своєї підписки 
  POST /api/Subscription/subscribe Отримати підписки або оновити її 

# Movies
GET /api/Movie Отримати PUBLISHED movies 
GET /api/Movie/available Отримати movies які доступні юзеру по його рівень доступу 
GET /api/Movie/watch/{id} Отримання URL-movie після підтвердження доступу 
POST /api/Movie/addMovie Додати Movie 
PUT /api/Movie/updateMovie Оновити Movie  
DELETE /api/Movie/deleteMovie Видалити Movie 
PATCH /api/Movie/publishMovie Publish or Unpublish movie 

##Test
#Avaliable users: 
Admin: 
Username: "admin" 
Password: "Admin123!" 

Manager: 
Username: "manager" 
Password: "Manager123!" 

Спочатку авторізуємось за адміна, додаємо фільми з різними рівнями доступу (0,1,2)
Далі ми можемо зарегиструвати юзера наприклад: 
{ 
  "userName": "TestUser123", 
  "displayName": "TestUser123", 
  "email": "TestUser123@gmail.com",  
  "password": "TestUser123!", 
  "confirmPassword": "TestUser123!", 
  "phoneNumber": "string", 
  "photoPath": "string", 
  "age": 32 
} 
Далі спробувати отримати фільми, підписати підписку і так далі. 

