create database InfiniteDB

use InfiniteDB

drop table department

create table Department
(Depid int primary key,
DepName varchar(30) not null,
DeptBudget float)

select * from Department

-- insert some rows into department

--insert into Department(Depid,DepName) values(1,'IT')

insert into Department values(7,'HR',15000),(4,'Operations',20000),
(6,'Accounts',10000),(3,'Admin',50000),(5,'Testing',12000)


Delete from Department where Depid=7

--sp_help Department

--update some value in the table

update Department set DeptBudget=75000 where Depid=1

drop table Employee

create table Employee
(EmpId int not null,
EmpName varchar(50) not null,
Gender char(10),
Salary decimal,
DepartmentId int references Department(Depid)
)

insert into Employee values(100,'Manohar','Male',6000,3)
select * from Employee
insert into Employee(EmpId,EmpName,Gender,Salary,DepartmentId) values(105,'shreya','Female',600,null),
(102,'Hema C','Male',6200,1)


UPDATE Employee
SET Salary = 6000
WHERE Salary < 6000;

-- altering table to add a primary key constraint

alter table Employee
add constraint pkemp primary key(EmpId)

--drop the primary key constraint

alter table Employee
drop constraint pkemp

-- drop the foriegn key constraint from employee
alter table Employee
drop constraint [FK__Employee__Depart__3D5E1FD2]

--add foreign key constraint

alter table Employee

add constraint fkdeptid foreign key(DepartmentId) references Department(Depid)

--drop a foreign key constraint
alter table Employee
drop constraint [UQ__Employee__5C7E359ED7D7BBB2]

-- adding a column after table creation
-- column name ,size,constraints
alter table Employee
add Phone varchar(12)

-- dropping a column from table
alter table employee
drop column phone

alter table Employee
add constraint uphone unique(Phone)

--adding check constraint 


ALTER TABLE Employee
ADD CONSTRAINT salcheck CHECK (Salary >= 6000);

