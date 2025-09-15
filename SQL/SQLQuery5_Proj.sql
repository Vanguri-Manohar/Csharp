create table products
(productId int primary key,
productname varchar(40),
price int,
Quantityavailable int)

insert into products values(101,'Laptops',53000,100),
(102,'Desktops',38000,50),(103,'Tablets',65000,35),
(104,'Mobiles',75000,70)

--create a productsales table to record sales

create table ProductSales
(ProductSalesId int primary key,
PrdId int,
QuantitySold int)

alter table productsales
add constraint fkprodid foreign key(prdid) references Products(Productid)

--will create a procedure to have the sales entry made and to update the products table

create or alter proc sp_Product_salesMade
@prdid int,@qtyto_sell int as
begin
--first let us check the stock available for the product we want to sell
	declare @stockavailable int
	select @stockavailable=Quantityavailable from products where productid=@prdid
	--if the qty_tosell is more than the stock available then we should raise an error
	if(@stockavailable is null)
	begin
		raiserror('Wrong Product',15,1)
	end
	if(@stockavailable<@qtyto_sell)
	begin
		raiserror('Not enough stock available',16,1)
	end
	--let us now start the dml
	--first we will reduce the qty avialble in products table
	update products set Quantityavailable=Quantityavailable-@qtyto_sell
	where productId=@prdid and Quantityavailable>0

	--after updation ,we will make an insertion in the productsales table
	--check if the table is having any data. If no, then some value, else value+=1
	declare @maxsaleid int

	select @maxsaleid = case 
	when max(productsalesid) is null then 0
	else max(productsalesid)
	end 
	from ProductSales 

	--INCREMENT  @maxsalesid by 1, to avoid pk violation.
	set @maxsaleid = @maxsaleid + 1

	--we can start inserting
	if @stockavailable>0
		insert into ProductSales values(@maxsaleid, @prdid, @qtyto_sell)
	else
		print 'not possible'
	--@@error - a global variable that has a non 0 value if there was an error, else 0
	if(@@ERROR <> 0)
	 begin
		print 'Error...rolling back'
		end
		else
		begin
			print'Success'
			end
		end

exec sp_Product_salesMade 101,50
select * from products
select * from ProductSales
delete from ProductSales where prdid=101


