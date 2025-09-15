create database MVCSecurityDB

use MvcsecurityDb

--create table to help authenticate using db sources

create table Employee(E_ID int primary key identity,
EName varchar(50),
Designation varchar(50),
Salary int)


create table Users(U_id int primary key identity,
UserPassword varchar(50))

alter table Users add UserName varchar(50)
--roll master table

create table RoleMaster( RId int primary key identity,
RoleName varchar(50))

--user role mapping table

create table UserRolesMapping
(
ID int primary key ,
UserId int not null references Users(U_id),
RoleId int not null references RoleMaster(RId))

select * from Users
select * from RoleMaster
select * from UserRolesMapping

update users set username='User' where U_id=1

insert into Users values('Admin@123','Admin')

insert into RoleMaster values('Admin'),('User'),('Guest'),('Customer')

insert into UserRolesMapping values(100,1,2),(101,1,4)
insert into UserRolesMapping values(102,4,1),(103,4,2),(104,4,3),(105,4,4)
insert into UserRolesMapping values(106,2,4),(107,3,3)

select * from Employee
insert into Employee values('Naveen','Team Lead',60000),('Mahesh','SE',50000)

