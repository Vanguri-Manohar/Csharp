-- creating table level constraints

create table dummy
(did int,
dname varchar(20),
dref int,
constraint PK_dummy primary key (did,dname),
constraint Fk_dref foreign key(dref) references Department(depid))

alter table Employee nocheck constraint salcheck

select * from Employee
insert into employee values(103,'aditya','male',6300,2,'21234')
insert into employee values(104,'Poorna','female',6250,4,98775)
--enabling check constraint

alter table Employee check constraint salcheck

--deleting

insert into dummy values(1,'aa',1),(2,'bb',2)
select * from dummy
delete from dummy where did=1
truncate table dummy

update Employee set Phone='7777' where EmpName='manohar'
update Employee set Phone='8787' where EmpName='shreya'

alter table Employee
add constraint Uphone unique(Phone)

--default constraints
alter table department 
add constraint defbudget default 5000 for DeptBudget

-- to effect the default values,we have to avoid the column in the insert statement

insert into Department(Depid,DepName) values(7,'purchase')

select * from Department

--selection and projection
select * from Employee
select EmpName,salary from Employee 

--top records
select top 3 * from Employee

--top percentage
select top 10 percent empname from Employee

--alias

select empid EmployeeIdentificationNumber from employee

select empid 'Employee Identification Number' from employee

select empid [Employee Identification Number] from employee

-- computional columns/arithmetic operators

select empname as 'Employee Name',salary 'Monthly salary',(salary*12) as 'Annual Salary',
(salary/30) 'Daily Salary' from Employee
--calculated or computed columns at the definition
drop table dummy
create table dummy
(did int,
dprice int,
dqty int,
dtotal as(dprice*dqty))

insert into dummy values(1,null,10)
select * from dummy

--relation operators

select * from employee where gender='male'
select * from employee where salary>=60000
select * from Employee where DepartmentId<>1
select * from employee

select empname, (salary+1000)  'salary' from employee where DepartmentId = 2

--logical operator
select * from employee where (Salary>6000 and salary<6300) or DepartmentId = 2

select * from Employee where DepartmentId!=1

--between and not between(for inclusive ranges)

select * from employee where Salary between 6000 and 6300
select * from employee where Salary  not between 6000 and 6300

--null values
select * from employee where DepartmentId is null

select * from employee where DepartmentId is not null

--in operator
-- fetch all employees  who work for dept 1 and 2

select * from employee where DepartmentId in(1,3)

select * from employee where DepartmentId not in(1,3)

--aggregates
select max(salary) from Employee
select avg(Salary) 'Average Salary' from Employee
select max(salary) as 'Max Salary', min(salary) as 'Min salary', AVG(salary) as 'avg salary' from Employee
select count(departmentid) 'count of dept id' from Employee
select count(distinct(departmentid))'distinct deptid' from Employee

select count(*) from Employee --includes null and duplicates

--wild card characters with like
--%[percentile]-substitution of 0,1 or more characters
--_[underscore]-substitutes characters with in the given range
--[range]-subsitutues characters within the given range
--^[carat] substitutes characters not within the given range

select * from employee where EmpName like 'A%'
select * from employee where EmpName like '%A'
select * from employee where EmpName like '%H%'

--get employee names which have i,e,h as their 2nd character

select * from Employee where EmpName like '_[ieh]%'
 

select * from employee where EmpName like 'A_[ih]%'

select * from employee where EmpName like 'm__[oh]%'

--string operations
select CONCAT('Happy ' ,'Birthday ','to ','you ','2025')
select replace('Jack and Jill','j','Bl')
select ASCII('D')

--date operations
select GETDATE()
select CONVERT(varchar(11),getdate())
select datename(dw,GETDATE())

select SUBSTRING(convert(varchar(11),getdate(),113),4,8 )as[Month yyyy] 

--sorting

select * from Employee 
order by EmpName desc

--multiple col sorting
select * from Employee 
order by DepartmentId, Salary desc

--alias
select empname as 'employeename', salary as 'emp sal', departmentid from Employee
order by DepartmentId, [emp sal] desc

--columns not in select list 
select empname as 'employeename', salary as 'emp sal'from Employee
order by DepartmentId, [emp sal] 

update employee set departmentid = 1 where EmpName='shreya'

--group by
--write a query to find all employees who earn more than average of salary
--find dept wise avg salary where avg salary>5700


SELECT departmentid, AVG(salary) 'avgsalary'
FROM employee
GROUP BY departmentid
HAVING AVG(salary) > 6000;

select DepartmentId,sum(salary) from employee
group by DepartmentId

select sum(salary) from employee
group by DepartmentId

--find dept wise average salary
select Departmentid,AVG(salary) 'Average Sal' from employee
group by DepartmentId
order by[Average Sal]
--dept wise ,gender wise avg sal
select departmentid,gender,avg(salary) as Average from Employee
group by DepartmentId,Gender
order by[DepartmentId]
--count no of males and females 
-- count no of males and females per department


SELECT gender, COUNT(gender) 'Number of people'FROM employee GROUP BY gender
SELECT departmentid, gender, COUNT(gender) 'Number of people' FROM employee GROUP BY departmentid, gender
--dept wise count of male and female employees where the count is >=2

select Departmentid,gender, count(gender)'countgender' from employee 
group by Departmentid,gender
having count(gender)>=1

--rewrite the above query to list the deptname wise avg salary being >5700

select depname ,AVG(salary) as average  from Employee,Department
where Employee.DepartmentId=Department.depid
group by depname
having AVG(salary)>6000
order by DepName

--above query with table aliases and references

select d.depname,avg(e.salary) as 'Average Salary'
from Department d ,Employee e
where d.Depid=e.DepartmentId
group by depname
having AVG(salary)>6000
order by DepName

--for each deptname ,find the sum of salary where sum>11000
select d.depname,sum(e.salary) as 'sum of salary'
from Department d ,Employee e
where d.Depid=e.DepartmentId
group by depname
having sum(salary)>11000
order by DepName

select round(45.926,2)
--joins
/*
--cross joins(cartesian product)
--Equi/Natural/Inner Join(excat matching of records from 2 or more tables)
--outer join(matching+non matching records)
    --left outer join
	--right outer join
	-- full outer join
-- self join
*/

--1.cross join

select * from Employee,Department

--2. Equi/Natural/Inner join

select depname,empname,salary
from Department,Employee where Department.Depid=Employee.DepartmentId

--or
select depname,empname,salary
from Department join Employee
on Department.Depid=Employee.DepartmentId

-- outer join(left outer join)

select depname,empname,salary
from Department left outer join Employee
on Department.Depid=Employee.DepartmentId

--or
select depname,empname,salary
from Department left join Employee
on Department.Depid=Employee.DepartmentId

--right outer join

select depname,empname,salary
from Department right outer join Employee
on Department.Depid=Employee.DepartmentId

--or
select depname,empname,salary
from Department right join Employee
on Department.Depid=Employee.DepartmentId

--full join

select depname,empname,salary
from Department full outer join Employee
on Department.Depid=Employee.DepartmentId

--or
select depname,empname,salary
from Department full join Employee
on Department.Depid=Employee.DepartmentId

--self join
--display all supervisors names and their subordinates names 
--select t1.empname as 'Supervisor name',t2.empname as 'subordinates name'
--from Employee t1 join Employee t2
--on t1.EmpId=t2.mgrid

--find all employees who earn more than 'hema c'

select salary from employee where EmpName='Hema C'

select * from employee where salary>6200
select * from employee where salary>  --main query
									(select salary from employee where EmpName='hema c')

--multi row subquery

select empname,salary from Employee where salary >any		
						(select salary from employee where DepartmentId in (1,3))


select empname,salary from Employee where salary <any		
						(select salary from employee where DepartmentId in (1,3))

select empname,salary from Employee where salary <all
						(select salary from employee where DepartmentId in (1,2))

select empname,salary from Employee where salary >all
						(select salary from employee where DepartmentId in (1,2))


select empname,salary from Employee where salary =any
						(select salary from employee where DepartmentId in (1,2) )



select empname,salary from Employee where salary in
						(select salary from employee where DepartmentId in (1,3) )


select empname,salary from Employee where salary in
						(select salary from employee where EmpName like '_[ieh]%' )
--display list of employees who work in dept as that of employee 102 and earns salary >  employee 100
 
select * from Employee e where salary>(select avg(salary) from Employee e2 where e.Depid =e2.Depid)