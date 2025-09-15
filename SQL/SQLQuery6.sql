--multi statement table valued functions

create or alter function fn_GetEmp_ByGender(@egen varchar(8))
returns 
@EmpBygender table(EmpNumber int,EmployeeName varchar(max),Gender varchar(8))
as
	begin
	--bulk insertion
		insert into @EmpBygender select empid,empname,gender from Employee 
		where Gender=@egen
			--incase there were issues in bulk insertion
			--we can try to handle exception
		if @@ROWCOUNT=0
			begin
			 insert into @EmpBygender values(0,'No Employee Found with the given gender',null)
			end
			return 
	end

	-- to execute the above
	select * from dbo.fn_GetEmp_Bygender('Male')
	----write a multi statement function to return customers by their country name (given country name)
 create or alter function fn_getCustomersByCountry(@Country1 varchar(10))

returns

@EmpByCountry table(Empid int,LName varchar(30),FName varchar(30),country varchar(30))
as
begin
	insert into @EmpByCountry select EmployeeID,LastName,FirstName,Country from Employees
	where Country=@Country1
		if @@ROWCOUNT=0
			begin
			 insert into  @EmpByCountry values(0,null,null,'No Employee Found with the given country')
			end
			return 
	return
end
select * from dbo.fn_getCustomersByCountry('USA')
 
 -----------------------------------------------------------
 --Indexers in Infinite Db
 create table TestTable
 (TestId int,
 TestName varchar(max),
 TestDate Date)

 insert into TestTable values(6,'Csharp','2025/07/23'),(null,'SQL','2025/07/25'),
 (1,'API','2025/08/25')

 select * from TestTable

 --creating a cluster index

 create clustered index idx_tid on TestTable(testid) 

 --the above only sorts the physical order
 
 --dropping an index from a table

 drop index TestTable.idx_tid

 --creating a unique clustered index

 create unique clustered index idx_u on TestTable(testid) 

 --non clustered indexes

 create index idxtestname on TestTable(testdate)

 --the above way of creating indexes will always create a non-clustered,non unique index only

 create unique nonclustered index idxname on department(depname)

 select * from Department

 insert into Department values(8,'Hr',7000) -- unique nonclustered protects from duplicate entries

 create nonclustered index idxname on employee(empname)

 select * from Employee

 insert into Employee values(101,'Hema C','Male',6500,2,9087)

 --filtered indexes
 create index idxsalary on Employee(salary) where salary>1600

  