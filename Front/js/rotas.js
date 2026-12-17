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
        }
    }

};