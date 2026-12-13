// Tabular Editor script: adiciona as 6 medidas novas na tabela @Medidas.
var t = Model.Tables["@Medidas"];

void Add(string name, string expr, string fmt, string folder) {
    var m = t.AddMeasure(name, expr);
    m.FormatString = fmt;
    m.DisplayFolder = folder;
}

Add("Share Volume Clientes %",
    "DIVIDE([Volume Realizado], CALCULATE([Volume Realizado], ALL(dClientes)))",
    "0.0%", "_Medidas_Vendas_DRE");

Add("Concentracao Top-3 %",
    "DIVIDE(SUMX(TOPN(3, ADDCOLUMNS(VALUES(dClientes[Nome_Cliente_Grupo]), \"V\", [Volume Realizado]), [V], DESC), [V]), CALCULATE([Volume Realizado], ALL(dClientes)))",
    "0.0%", "_Medidas_Vendas_DRE");

Add("Contas Ativas",
    "DISTINCTCOUNT(dClientes[ID_Cliente])",
    "#,##0", "_Medidas_Vendas_DRE");

Add("Pareto Clientes %",
    "VAR cur = [Volume Realizado] VAR tot = CALCULATE([Volume Realizado], ALL(dClientes)) VAR ranked = FILTER(ALL(dClientes[Nome_Cliente_Grupo]), [Volume Realizado] >= cur) RETURN DIVIDE(SUMX(ranked, [Volume Realizado]), tot)",
    "0.0%", "_Medidas_Vendas_DRE");

Add("Ocupacao Planta Mais Ocupada %",
    "MAXX(VALUES(dPlantas[ID_Planta]), [Utilizacao Capacidade])",
    "0.0%", "_Medidas_Producao");

Add("Delta Receita Produto R$",
    "[Receita Realizada] - [Receita Ano Anterior Estimada]",
    "\"R$\" #,##0", "_Medidas_Vendas_DRE");

// Se a pasta _Medidas_Producao nao existir, TE cria implicitamente via DisplayFolder.
