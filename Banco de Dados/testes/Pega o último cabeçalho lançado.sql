 
   

-- Pega o último cabeçalho lançado
DECLARE @id_cf_cab INT = (SELECT MAX(id_cf_cab) FROM cf_cab);

-- 1) Cabeçalho
SELECT *
FROM cf_cab
WHERE id_cf_cab = @id_cf_cab;

-- 2) Parcelas
SELECT *
FROM cf_parc
WHERE id_cf_cab = @id_cf_cab
ORDER BY numero;

-- 3) Movimentos da conta bancária ligados às parcelas
SELECT m.*
FROM conta_bancaria_movto m
WHERE m.id_conta_bancaria_movto IN (
    SELECT id_conta_bancaria_movto
    FROM cf_parc
    WHERE id_cf_cab = @id_cf_cab
      AND id_conta_bancaria_movto IS NOT NULL
)
ORDER BY m.data;

-- 4) Plano de conta de cada parcela
SELECT pp.*, pc.codigo, pc.descricao
FROM cf_parc_plano_conta pp
JOIN plano_conta pc ON pc.id_plano_conta = pp.id_plano_conta
WHERE pp.id_cf_parc IN (SELECT id_cf_parc FROM cf_parc WHERE id_cf_cab = @id_cf_cab);