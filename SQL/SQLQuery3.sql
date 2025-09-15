
--set commands
create table Utable1(uid int identity,uname varchar(20),
ugrade char(1),upercentage int)

insert into Utable1 values('Manoj','A',85),('Nandini','A',80),
('Mehrun','B',65),('Nithin','B',60)

create table Utable2(uid int identity,uname varchar(20),
ugrade char(1),upercentage int)

insert into Utable2 values('Yogesh','A',85),('Susmitha','A',82),
('Monali','B',65),('Mahesh','B',60)


select * from Utable1
select * from Utable2

select uname,ugrade,upercentage from Utable1
union
select uname,ugrade,upercentage from Utable2

update Utable2 set uname='Manoj' where uname='Yogesh'

select uname,ugrade,upercentage from Utable1
union all
select uname,ugrade,upercentage from Utable2

--intersect
select uname,ugrade,upercentage from Utable1
intersect
select uname,ugrade,upercentage from Utable2

select uname,ugrade,upercentage from Utable1
except
select uname,ugrade,upercentage from Utable2


update Utable2 set uname ='Manoj' where uname is null

--for except

create table empdata(Id int identity,Ename varchar(20),Age int,City varchar(20))
insert into empdata values('Rahul',21,'Nodia'),('Vikram',21,'Chennai'),
('Dinesh',21,'Vizag')

create table BonusData(Bid int,Eid int,BonusAmt int)

insert into BonusData values(100,4,5000),(101,2,6000),(102,1,7000)

select * from empdata
select * from BonusData

select Id,Ename,BonusAmt from empdata left join BonusData on
empdata.Id=BonusData.Eid

select Id,Ename,BonusAmt from empdata right join BonusData on
empdata.Id=BonusData.Eid

select Id,Ename,BonusAmt from empdata right join BonusData on
empdata.Id=BonusData.Eid
except -- only gives the uncommon in 1st table
select Id,Ename,BonusAmt from empdata left join BonusData on
empdata.Id=BonusData.Eid

-- Constructing first CTE
with firstcte (EmployeeName, AnnualSalary, DepartmentName) as (
    select empname, (salary * 12), Department.DepName
    from Employee
    join Department on Employee.DepartmentId = Department.Depid
),

-- Second CTE using the first one
cte2 as (
    select DepartmentName, avg(AnnualSalary) as [Dept Annualsalary]
    from firstcte
    group by DepartmentName
    having avg(AnnualSalary) > 76000
)

-- Final query using cte2
select * from cte2 where [Dept Annualsalary] > 76500;



--eg 2 of cte
--dml with cte


with dmlcte(DepartmentNumber, DepartmentName, NewBudget)

as (select depid, depname, deptbudget from department)
 
--insertion

--insert into dmlcte values(10,'New Department',2500000)

--select * from department
 
--updation

--update dmlcte set NewBudget = 0 where DepartmentNumber = 10



delete from dmlcte where DepartmentNumber=1
select * from department

-- recursive ctes
with cte_week(n,wDay)
as (select 0,Datename(dw,0)	
union all
select n+1,datename(dw,n+1) from cte_week where n<6)

 --using the cte
 select n,wDay from cte_week 
 select datetime(dw,getdate())

 --used database assignment1
 select * from emp

 --Hierarchial queries with recursive cte
 with hccte(EmpNo,Ename,Manager,EmpLevel)
 as(select empno,ename,mgr_id,1 Emplevel
 from emp where mgr_id is null      --initial or first level 
 union all 
 select e.empno,e.ename,e.mgr_id,oq.emplevel+1  ---recursive values
 from emp e join hccte oq on e.mgr_id=oq.empno where e.mgr_id is not null)

 select * from hccte order by EmpLevel

 -- write a simple recursive cte to find all the months of a year

 with monthcte as(select 1 as 'MonthNumber',
 Datename(month,cast('2025-01-01' as Date)) as 'Monthname'
 union all
 select MonthNumber+1,
 datename(month,dateadd(month,Monthnumber,'2025-01-01'))
 from monthcte where MonthNumber<12)

 select * from monthcte

 -- create a recrsive query to display values from 1 to 10
 with ctr(initialvalue) as
 (select 1 union all
 select initialvalue+1 from ctr 
 where initialvalue<10)
 select * from ctr

 --T-SQL
 begin
 declare @v1 int=50,@v2 int =100
 declare @sum int=@v1
-- set @sum=@v1
print @sum
if(@v1>@v2)
	print 'v1 is greater'
else
	print 'v2 is greater'
end

select * from Employee

--eg2,using tsql increase the salary of all employees who are earning 
--less tham 104

begin
declare @sal int
declare @name varchar(30)
select @name=empname,@sal=salary from Employee where empid=104
if(@sal<=6250)
	begin
   set @sal=@sal+100
   print 'The revised salary is' + @name+ ' '+ cast(@sal as varchar(8))
	END
else
	begin
	print 'done'
	end
end 

--eg3
begin
declare @ctr int =1
while @ctr<=5
	begin
		print @ctr
		set @ctr=@ctr+1
	end
end
--while with break
begin
declare @ctr1 int =0
while @ctr1<=5
	begin
		set @ctr1=@ctr1+1 if @ctr1=4
		break
		print @ctr1
	end
end
-- while with continue
begin
declare @ctr2 int =0
while @ctr2<=5
	begin
		set @ctr2=@ctr2+1 if @ctr2=4
		continue
		print @ctr2
	end
end

--updating records using while loop
declare @min_id int
select @min_id=min(empid) from Employee
print @min_id

declare @rowcount bigint=0
declare @sal float,@rsal float;

--get the count of total rows to process
select @rowcount=max(empid) from Employee
select @sal=salary from Employee where empid=@min_id
while @min_id<=@rowcount
	begin
		select @rsal=salary from Employee where empid=@min_id
		if(@rsal<@sal)
		begin
		update Employee set Salary=@rsal+100
		where EmpId=@min_id
		end
		else
		begin
			print 'salary seems to be ok'
		end
		set @min_id=@min_id+1
	end


select * from Employee

--stored procedures
create procedure sp_greetings
as 
  begin
	select 'Hello and welcome to SQL procedurs'
  end
-- execute the procedure
execute sp_greetings

create proc sp_employeedata
as begin
select * from Employee where DepartmentId=2
end 

sp_employeedata
