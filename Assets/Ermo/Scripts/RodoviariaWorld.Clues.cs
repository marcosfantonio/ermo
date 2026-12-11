using UnityEngine;

namespace Ermo
{
    public sealed partial class RodoviariaWorld
    {
        // The terminal never explains itself outright. Four notes are left in
        // the places a night shift actually leaves paper: a restroom, the bus
        // that never left, the service corridor and the loading dock. Each one
        // carries one of the four seal keys and points to the next place, so
        // the player walks the trail instead of being told the answer.
        private void BuildClues()
        {
            // 1 - South restroom, on the wall beside the left doorway. Points
            // to the abandoned bus 23 at gate 3 on the apron.
            AddClue("Lacre 1/4 - Escala da limpeza",
                "TROCA DE TURNO - PORTÃO 3.\nO pintor não voltou; o bilhete dele ficou preso no ônibus 23, parado no portão 3.\nA chave deste lacre está presa no bilhete.\nPróximo destino: ônibus 23, portão 3.",
                "LACRE 1/4\nBUS 23",
                new Vector3(-48.45f, 1.9f, -106.18f), Vector3.forward, .62f, .46f);

            // 2 - Bus 23 windscreen. The ERMO bus waits at gate 3, so the
            // route sheet names service gate 3 and the dock, and mentions the
            // sealed volume that travelled with him.
            AddClue("Lacre 2/4 - Bilhete no para-brisa",
                "LINHA 23 - SERVIÇO NOTURNO.\nO passageiro desembarcou no portão 3 com um volume lacrado.\nLeve o volume à doca pelo portão de serviço 3.\nA chave deste lacre está presa no bilhete.\nPróximo destino: portão de serviço 3.",
                "LACRE 2/4\nPORTAO 3",
                new Vector3(-41.0f, 2.35f, 36.34f), Vector3.back, .60f, .44f);

            // 3 - Service spine wall, after the gate. The receiving notice
            // sends the player north past the dock and explains the four seals.
            AddClue("Lacre 3/4 - Aviso do corredor",
                "RECEBIMENTO - DOCA NORTE.\nO volume do pintor é um quadro emoldurado.\nGuarde-o na sala do fundo, depois da doca e dos caixotes.\nSão quatro lacres e quatro bilhetes: cada bilhete tem uma chave.\nA chave deste lacre está presa no bilhete.\nPróximo destino: doca norte, nos caixotes.",
                "LACRE 3/4\nDOCA",
                new Vector3(167.13f, MezzanineY + 1.55f, 96f), Vector3.left, .62f, .46f);

            // 4 - Pinned to the screening crates just before the sealed door.
            // The inventory names the last room and the painting's place in
            // front of the closed canteen; the fourth key is on this sheet.
            AddClue("Lacre 4/4 - Inventário da doca",
                "INVENTÁRIO - DOCA.\nVolume 1/1: quadro emoldurado.\nDestino: sala do fundo, na frente da cantina fechada, sob a placa CANTINA.\nA chave deste lacre está presa no bilhete.\nCom os quatro lacres abertos, a porta da sala técnica se abre.",
                "LACRE 4/4\nSALA TECNICA",
                new Vector3(185f, MezzanineY + 1.2f, 136.17f), Vector3.back, .64f, .44f);
        }
    }
}
