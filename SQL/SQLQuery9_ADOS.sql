use infinitedb

select * from Employee

use Northwind

select * from Region

sp_helptext[Ten Most Expensive Products]

create or alter  proc sp_getavgsal_empcount (@did int, @avgsal float output)  
as  
begin  
select @avgsal = avg(salary) from employee where DepartmentId = @did  
return (select count(empid) from employee where DepartmentId = @did)  
end
declare @avgSalary float;
declare @empCount int;
exec @empcount=sp_getavgsal_empcount
@did=2,@avgsal=@avgSalary output

select @avgSalary as avg_sal,@empCount as Empcount
