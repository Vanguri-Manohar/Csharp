use InfiniteDB

--misc functions

--isnull()
select isnull('Hello','replace value as null') as 'is null'
select isnull(null,'replace value of null')as 'isnull'

create table NullFucnCheck
(serialNo int,name varchar(20),loc varchar(20),
age int,occupation varchar(20))

insert into NullFucnCheck values(1,'HemaSai','India',22,'SE'),
(2,'Rakesh','UK',22,'Artist'),(3,'manohar','USA',null,'sde'),
(4,'nithin','Africa',null,'sde2')

select * from NullFucnCheck

select *,isnull(age,30) as 'new age' from NullFucnCheck

update NullFucnCheck set age=ISNULL(age,27) where loc='USA'

update NullFucnCheck set age =null where serialNo=2

insert into NullFucnCheck values(5,'Thamrai','canada',isnull(null,25),'Banker')

--coalesce
declare @str1 char,@str2 char,@str3 char
----all values are null
select coalesce(@str1,@str2) as 'coalesce results',
case
 when @str1 is not  null then @str1
 when @str2 is null then 'is a null value'
 end as 'Case Result'


 select* from Employee