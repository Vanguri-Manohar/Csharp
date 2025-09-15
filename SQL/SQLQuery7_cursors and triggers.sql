create or alter trigger trgUpdateAudit
on employee
for update
as
begin
declare @id int,@olddept int,@newdept int
declare @oldename varchar(40),@newename varchar(40)
declare @oldsal float,@newsal float
 
declare @auditdata varchar(max)
select * from deleted
select * from inserted
 
select * into #temptable from inserted
select * from #temptable
 
while(exists(select empid from #temptable))
  begin
  set @auditdata=''
select top 1 @id = empid, @newename = empname, @newsal = salary, @newdept = departmentid 
from #temptable;
 
select @oldename = empname, @oldsal = salary, @olddept = departmentid 
from deleted 
where empid = @id;
 
  set @auditdata = 'Employee with id:' + cast(@id as varchar(5)) + 'changed'
 
  if(@oldename <> @newename)
   begin
    set @auditdata=@auditdata+'the name from '+ @oldename + 'to' + @newename
   end
  if(@oldsal <> @newsal)
   begin
    set @auditdata=@auditdata+'the salary from '+ cast(@oldsal as varchar(20)) + 'to' + cast(@newsal as varchar(20))
   end
   if(@olddept <> @newdept)
   begin
    set @auditdata=@auditdata+'the name from '+ cast(@olddept as varchar(20)) + 'to' + cast(@newdept as varchar(20))
   end
 
   insert into Auditlog values(@auditdata,getdate())
   --next row selection
   delete from #temptable where empid=@id 
   end
end
 
select * from employee where gender='female'
update employee set Salary=Salary+50 where gender = 'female'
 
 
select * from employee


CREATE OR ALTER TRIGGER trgDeleteAudit
ON Employee
FOR DELETE
AS
BEGIN
 
    -- Insert audit entries for each deleted row
    INSERT INTO AuditLog
    SELECT 
        'Employee with ID: ' + CAST(empid AS VARCHAR(5)) +
        ', Name: ' + empname +
        ', Salary: ' + CAST(salary AS VARCHAR(10)) +
        ', Department: ' + CAST(DepartmentId AS VARCHAR(5)) +
        ' has been deleted.',
        GETDATE()
    FROM deleted
END
 
DELETE FROM Employee WHERE empid = 102

select * from auditlog
--instead of triggers are used to resolve issues with view updations

create or alter view vwEmpbyDept  
as select empid, empname,salary, phone,department.depname from employee join department  
on employee.departmentid = department.depid


create or alter trigger trg_ViewIns_Insteadof
on vwempbydept    -- trigger on a view relation
instead of insert
as
 begin
  declare @departmentid int
  --first let us check if the given department in the insert clause is valid ('Accounts')
  set @departmentid = (select depid from department d, inserted where inserted.depname = d.DepName)

  --now we will check the data  in the variable @departmentid
  if(@departmentid is null)
    begin
	 raiserror('Invalid Department name.. terminating', 16,1)
	 return
	 end

	 --if the @departmentid is valid
	 insert into employee(empid,empname,salary,phone,DepartmentId)
	 select empid,empname,salary,phone,@departmentid from inserted
end  

insert into vwEmpbyDept values(250,'Vijay',6000,'74423553','Operations') 
select * from Employee

--update 

create or alter trigger sample
on vwempbydept
instead of update
as
begin
    -- Variable declarations
    declare @newdeptid int;
    declare @empid int;
    declare @deptname varchar(50);
    -- Get updated values from inserted pseudo-table
    select @empid = empid, @deptname = depname from inserted;
    -- Lookup the deptid from the department table
    select @newdeptid = depid
    from department
    where depname = @deptname;
    -- Validate the department name
    if @newdeptid is null
    begin
        raiserror('Invalid department name for update', 16, 1);
        return;
    end
    -- Update the employee table’s departmentid
    update employee
    set departmentid = @newdeptid
    where empid = @empid;
end;
update vwempbydept
set depname = 'Operations'
where empid = 250;
 
select * from vwEmpbyDept
select * from Department
select * from Employee

--cursors
--eg1
--if we need any variables we can declare it first
declare @pname varchar(25),@price int,@qty int
--declare a cursor
declare prd_cursor cursor 
for select productname,price,quantityavailable from products


--update products set Quantityavailable=50 where productname='Laptops'

--open the cursor
open prd_cursor
--read the data from the cursor
fetch next from prd_cursor into @pname,@price,@qty
--iterate the cursor set till we have no more rows

while @@FETCH_STATUS=0
	begin
		print 'The Product Name'+ @pname + ' '+ 'costs' + cast(@price as varchar(10))+
		'and the Available Quantity is'+ cast(@qty as varchar(5))
		fetch next from prd_cursor into @pname,@price,@qty
	end
	--close the cursor
	close prd_cursor
deallocate prd_cursor
--eg2
--cursor with tsql
declare @sal float,@ename varchar(40)
declare empcursor cursor
for select empname,salary from Employee
open empcursor
fetch next from empcursor into @ename,@sal
while @@FETCH_STATUS=0
begin
	if(@sal>800)
		begin
			print @ename + ' Increment not  needed' + cast(@sal as varchar(10))
		end
	else 
		begin
			print @ename +' '+' needs an increment'
		end
	fetch next from empcursor into @ename,@sal
end
close empcursor
deallocate empcursor

--eg3
--static cursor
declare @staticename varchar(30),@staticsal float 
declare emp_static cursor static 
for select empname,salary from Employee
open emp_static

fetch relative 3 from emp_static into @staticename,@staticsal
while @@FETCH_STATUS=0
	begin
	if(@staticsal>6500)
		begin
		print @staticename +'Earns '+ cast(@staticsal as varchar(8))
		end
	else
		begin
		print @staticename + 'needs increment'
		end
	fetch prior from emp_static into  @staticename,@staticsal
	end
	fetch relative 5 from emp_static into @staticename,@staticsal
	print @staticename
	fetch next from emp_static into @staticename,@staticsal
	print @staticename
close emp_static
deallocate emp_static

select * from Employee

--eg 4 dynamic cursor

declare @empname varchar(40),@empsal float
declare emp_dynamic cursor dynamic
for select empname,salary from Employee
open emp_dynamic
fetch next from emp_dynamic into @empname,@empsal

while @@FETCH_STATUS=0
	begin
		if(@empsal<6500)
			begin
				print 'current salary of :'+@empname +'is'+ cast(@empsal as varchar(8))
				update Employee
				set Salary=Salary+500 where current of emp_dynamic

				--let us get the updated salary from the table
				select @empsal=salary from Employee where EmpName=@empname
				print 'Revised salary of "'+ @empname + 'is' + cast(@empsal as varchar(8))
			end
		else
			begin
				print @empname + 'is earning well'
			end
		fetch next from emp_dynamic into @empname,@empsal
	end
  
close emp_dynamic
deallocate emp_dynamic

--file groups
--create database FilesDB on primary
--(
----primary group
--Name='FilesDB'
--filename='.mdf'
--size=5mb,
--maxsize=unlimited,
--filegrowth=1024kb
--)

--secondary
filegroup FDgrp1 