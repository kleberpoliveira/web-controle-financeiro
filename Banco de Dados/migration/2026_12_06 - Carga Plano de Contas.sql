DELETE FROM plano_conta WHERE id_plano_conta > 6 
GO
DBCC CHECKIDENT ('plano_conta', RESEED, 10);
GO
INSERT INTO plano_conta (codigo, descricao)
SELECT v.codigo, v.descricao
FROM (VALUES
    -- ENTRADAS
    ('01',       N'Entradas'),
    ('01.01',    N'Folha de Pagamento'),
    ('01.01.01', N'Salário'),
    ('01.01.02', N'Férias'),
    ('01.01.03', N'Décimo terceiro'),
    ('01.01.04', N'PPR'),
    ('01.01.05', N'Vale Alimentação'),
    ('01.02',    N'Extras'),
    ('01.02.01', N'Caronas BlaBlaCar'),
    ('01.02.02', N'Extras Pai/Mãe'),
    ('01.02.03', N'Extras diversos'),
    ('01.03',    N'Depósitos Pai'),
    ('01.03.01', N'Depósitos Pai'),
    ('01.05',    N'Créditos Financeiros'),
    ('01.05.01', N'Credito Parcelamento'),
    ('01.05.02', N'Retorno Cripto Moeda'),
    ('01.05.03', N'Retorno Poupança Diversas'),
    ('01.05.04', N'Outros'),

    -- SAÍDAS
    ('02',       N'Saídas'),
    ('02.01',    N'Moradia'),
    ('02.01.01', N'Aluguel'),
    ('02.01.02', N'Luz'),
    ('02.02',    N'Mercado'),
    ('02.02.01', N'Alimentação'),
    ('02.02.02', N'Almoço'),
    ('02.02.03', N'Mercado Bobiça'),
    ('02.03',    N'Saúde'),
    ('02.03.01', N'Plano de Saúde'),
    ('02.03.02', N'Farmácia'),
    ('02.03.03', N'Exames'),
    ('02.03.04', N'Consultas'),
    ('02.04',    N'Carro'),
    ('02.04.01', N'Gasolina'),
    ('02.04.02', N'Manutenção'),
    ('02.04.03', N'Seguro'),
    ('02.04.04', N'Documento'),
    ('02.04.05', N'Pedagio'),
    ('02.05',    N'Pai'),
    ('02.05.01', N'Pai'),
    ('02.06',    N'Lazer'),
    ('02.06.01', N'Festa'),
    ('02.06.02', N'Lanche Festa'),
    ('02.06.03', N'Lanche'),
    ('02.06.04', N'Café'),
    ('02.06.05', N'Barsinho'),
    ('02.06.06', N'Outros'),
    ('02.07',    N'Compras'),
    ('02.07.01', N'Compras diversas'),
    ('02.07.02', N'Vestuário'),
    ('02.07.03', N'Casa/Utensílios'),
    ('02.08',    N'Doações'),
    ('02.08.01', N'Doações'),
    ('02.09',    N'Despesas Financeiras'),
    ('02.09.01', N'Emprestimos'),
    ('02.09.02', N'Emprestimo mãe'),
    ('02.09.03', N'Parcelamento Fatura Cartão'),
    ('02.09.04', N'Juros / Multas / Tarifas bancárias'),
    ('02.10',    N'Sarah'),
    ('02.10.01', N'Pensão'),
    ('02.10.02', N'Materiais'),
    ('02.10.03', N'Diversos'),
    ('02.10.04', N'Presentes'),
    ('02.11',    N'Serviços/Consumo'),
    ('02.11.01', N'Telefone'),
    ('02.11.02', N'Internet'),
    ('02.11.03', N'NetFlix'),
    ('02.11.04', N'Spotify'),
    ('02.11.05', N'Estacionamento'),
    ('02.11.06', N'Academia'),
    ('02.12',    N'Investimentos'),
    ('02.12.01', N'PREVISC'),
    ('02.12.02', N'Cripto Moeda'),
    ('02.12.03', N'Poupança Diversas')
) AS v(codigo, descricao)
WHERE NOT EXISTS (SELECT 1 FROM plano_conta p WHERE p.codigo = v.codigo)
ORDER BY v.codigo;

-- Conferência
SELECT id_plano_conta, codigo, descricao
FROM plano_conta
ORDER BY codigo;


insert into plano_conta select '02.02.04','Produto Limpesa e Higiene';
insert into plano_conta select '02.02.05','Outros';


