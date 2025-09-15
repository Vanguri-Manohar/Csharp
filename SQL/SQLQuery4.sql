--procedures
--write a procedure that caluclates whether an employee is elegible for tax or not
select (salary*12) from Employee
create or alter proc sp_Taxclauclator int,@annualsal float output,@eid
as
begin
	declare @tempsal float 
	select @tempsal=(salary*12) from Employee where empid=@eid
	if @tempsal>78000
		begin
			set @annualsal=@tempsal
		end
	else
		print 'No tax can be deducted'
end

declare @outannualsal float,@tax int
exec sp_Taxclauclator @eid=106,@annualsal=@outannualsal output
set @tax=@outannualsal*10/100
print 'sal earned is'+ cast(@outannualsal as varchar(8))
print 'tax decucted is'+cast(@tax as varchar(8))

--ex,create a proc that takes employee number and outputs the manager name and sal
create or alter proc sp_Empdetails
@employeeno int,@mgr_id int output,@salary int output,@empname varchar(20) output 
as 
begin
	select @mgr_id=mgr_id from emp where empno=@employeeno
	select @salary =salary from emp where empno=@employeeno
	select @empname =ename from emp where empno=@mgr_id
end

declare @mgrid_1 int,@salary1 int , @managername varchar(20)
exec sp_Empdetails 7698,@mgrid_1 output,@salary1 output,@managername output
print 'mgr_id:'+cast(@mgrid_1 as varchar(20))
print 'Employee Salary:'+cast(@salary1 as varchar(20))
print 'manager name:'+cast(@managername as varchar(20))

--drop procedure sp_Empdetails to drop 

select * from emp

--error handling

create or alter proc sp_chkerror
as
begin
	begin try
		select salary+ ename from emp where empno=7369
	end try
	begin catch
		select 'some conversion error occured,....'
	end catch
end

sp_chkerror

select * from sysmessages where error =8114

sp_addmessage 64000,14,'Arthimetic overflow'

--full example with dml operations,error handlers,system variables in a procedure






