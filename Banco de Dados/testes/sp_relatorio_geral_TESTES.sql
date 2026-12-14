
sp_relatorio_geral '2026-01-01'


							DESCRICAO										forma_pagto					origem_pagamento		tipo_compra

CARTÃO						instituicao_pagamento														'CARTAO'

Debito em Conta
Pix  
forma_pagto					descricao+'('+instituicao_pagamento+')'			<>'BOLETO' E 'SAQUE'		'CONTA'				'PARCELADO'			


forma_pagto					descricao										'BOLETO'					'CONTA'

 
forma_pagto					descricao																	'INDEFINIDO'
  
 
OUTROS PIX SAQUES			descricao+'('+instituicao_pagamento+')'			'SAQUE'	E 'PIX_SAIDA'		'CONTA'				'VISTA'
 

 
   