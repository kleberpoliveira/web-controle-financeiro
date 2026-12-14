alter table cf_cab add ind_boleto bit
update cf_cab set ind_boleto  = 0 
alter table cf_cab alter column ind_boleto bit not null