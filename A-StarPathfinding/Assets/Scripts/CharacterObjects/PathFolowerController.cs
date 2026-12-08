using System;
using UnityEngine;

public class PathFolowerController : MonoBehaviour
{
    // Script Que controla e gerencia o script PathFolower
    //      Este script é responsável por gerenciar o PathFolower,
    //      que é um componente que permite que um GameObject siga um caminho definido por uma série de pontos.
    //      Ele fornece métodos para configurar o PathFolower,
    //      definir um novo alvo e iniciar a busca de caminho.

    private Grid_Generator gridGen;
    public PathFolower pathFolower;



    private Vector3 targetPos;
    private Action afterWalkCall;
    // Start is called once before the first execution
    // of Update after the MonoBehaviour is created

    /////////////////////////////////////
    /**/
    //private bool debug = true; /**/
    /////////////////////////////////////

    public void pathFolowerControllerSetUp(Grid_Generator gridGen, Action afterWalkCall = null)
    {
        this.gridGen = gridGen;
        this.afterWalkCall = afterWalkCall;
        pathFolower.pathFolowerSetUp(gridGen, Vector3.negativeInfinity, 0, AfterWalk);
    }
    public void serchNewPathSetUp(Vector3 targetPos)
    {
        this.targetPos = targetPos;
        //bool sa = grid.GetXYZ(targetPos, out int x, out int y, out int z);
        FindPath(targetPos);
    }
    private void FindPath(Vector3 target)
    {
        pathFolower.setNewTarget(target);
        //grid.pathfinding.FindPath(transform.position, targetPos);
        pathFolower.FindPath(transform.position, targetPos);
        pathFolower.canWalk();
    }

    public void AfterWalk()
    {
        afterWalkCall();
    }
}
