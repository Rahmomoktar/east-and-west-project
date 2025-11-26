create database BariyoGalbeed2;
use BariyoGalbeed2;


create table Customer(
  cus_id int primary key ,
  cus_name varchar (200) not null,
  cus_address varchar(200) not null,
  cus_gender varchar (200) not null,
  cus_phone int ,
  date date ,
);

create table Tripes(
  trip_id int primary key ,
  trip_travel varchar (200) not null,
  cus_id int foreign key references Customer(cus_id),
  cus_name varchar (200) not null,
  trip_from_come varchar (200) not null,
  trip_from_where varchar (200) not null,
  date date,
);

create table Employees(
  emp_id int primary key ,
  emp_name varchar (200) not null,
  emp_address varchar (200)  not null,
  emp_shift varchar (200) not null,
  emp_gender varchar (200) not null,
  emp_phone int,
  emp_salary int ,
  date date ,
);

create table Company(
  com_id int primary key ,
  com_name varchar (200) not null,
  emp_id int foreign key references Employees(emp_id), 
  emp_name varchar (200) not null,
  emp_gender varchar (200) not null,
  cus_id int foreign key references Customer(cus_id),
  cus_name varchar (200) not null,
  cus_gender varchar (200) not null,
  date date ,
);



create table Salary (
  sal_id int primary key ,
  emp_id int foreign key references Employees(emp_id), 
  emp_name varchar (200) not null,
  emp_gender varchar (200) not null,
  emp_shift varchar (200 ) not null, 
  emp_salary int ,
  Act_salary  int,
  Balance int ,
  date date ,
);

create table Travels(
   trav_id int primary key ,
   trav_location varchar (200) not null,
   cus_id int foreign key references Customer (cus_id) ,
   cus_name varchar (200) not null,
   dri_id  int foreign key references Drivers(dri_id),
   dri_name VARCHAR(100),
   veh_id INT  foreign key references Vehicles(veh_id),
   veh_type varchar (200) not null,
   trav_time int,
   trav_start varchar (200) not null,
   trav_end varchar (200) not null,
   date date ,

);

create table Orders(
  or_id int primary key ,
  or_name varchar (200) not null,
  cus_id int foreign key references Customer(cus_id),
  cus_name varchar (200) not null,
  ticket_price int ,
  ticket_place varchar (200) not null,
  trav_id int foreign key references Travels(trav_id),
  trav_location varchar (200) not null,
  trav_time int,
  trav_start varchar (200) not null,
  trav_end varchar (200) not null,
  date date
);

create table Payment(
  pay_id int primary key ,
  pay_method varchar (200) not null,
  or_id int foreign key references Orders(or_id),
  or_name varchar (200) not null,
  cus_id int foreign key references Customer(cus_id),
  cus_name varchar (200) not null,
  ticket_price int ,
  discout int ,
  total int,
  date date,
);


create table Cargo(
  car_id int primary key ,
  car_name varchar (200) not null,
  sent_type varchar (200) not null,
  from_sent varchar (200) not null,
  from_where varchar (200) not null,
  person_sent varchar (200) not null,
  person_take varchar (200) not null,
  date date ,
);

CREATE TABLE Drivers (
    dri_id  int PRIMARY KEY,
    dri_name VARCHAR(100),
    license_grade VARCHAR(20),
    contact_number VARCHAR(15),
	date date
);

CREATE TABLE Vehicles (
    veh_id INT  PRIMARY KEY,
	veh_type varchar (200) not null,
	dri_id  int foreign key references Drivers(dri_id),
    dri_name VARCHAR(100),
    license_grade VARCHAR(20),
    model VARCHAR(50),
    capacity int,
	date date ,
);


CREATE TABLE Routes (
    route_id INT PRIMARY KEY,
	route_tpye varchar (200) not null,
    veh_id int foreign key references Vehicles(veh_id),
	veh_type varchar (200) not null,
	dri_id  int foreign key references Drivers(dri_id),
    dri_name VARCHAR(100),
    start_location VARCHAR(100),
    end_location VARCHAR(100),
    distance int,
    estimated_time int,
	date date
);


create table userlogin(
  username varchar (200) not null,
  password int,
  usertype varchar (300) not null 
);