const Rotas = {

    home: {
        get: () => '/home' 
    },

    plano_conta: {
        async listar() {
            return await Utils.apiFetch('/plano_conta/listar');
        }
    },

    cartao: {
        async listar() {
            return await Utils.apiFetch('/cartao/listar');
        },

        // Move parcelas de cartão para a fatura de outro mês/ano
        async moverParcelas(payload) {
            return await Utils.postJson('/movimentosdocartao/moverparcelas', payload);
        }
    },

    conta_bancaria: {
        async listar() {
            return await Utils.apiFetch('/conta_bancaria/listar');
        }
    },

    saida: {
        async lancarSaidas(payload) {
            return await Utils.postJson('/saidas/lancarsaidas', payload);
        }
    },
    
    relatorios: {
        async geral(payload) {
            return await Utils.postJson('/geral', payload);
        },
       
        async movimentosDaConta(payload) {
            return await Utils.postJson('/movimentosdaconta', payload);
        },

        async movimentosDoCartao(payload) {
            return await Utils.postJson('/movimentosdocartao', payload);
        }
    }

};