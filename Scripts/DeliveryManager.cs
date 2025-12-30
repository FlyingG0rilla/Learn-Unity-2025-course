using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeliveryManager : MonoBehaviour
{

    public event EventHandler OnRecipeSpawned;
    public event EventHandler OnRecipeCompleted;
    public event EventHandler OnRecipeSucces;
    public event EventHandler OnRecipeFailed;

    public static DeliveryManager Instance { get; private set; }


    [SerializeField] private RecepieListSO recepieListSO;

    private List<RecepieSO> waitingRecepieSOList;
    private float spawnRecipieTimer;
    private float spawnRecipieTimerMax = 4f;
    private int waitingRecepieMax = 4;
    private int succesfullRecepiesAmount = 0;

    private void Awake()
    {
        Instance = this;

        waitingRecepieSOList = new List<RecepieSO>();
    }

    private void Update()
    {
        spawnRecipieTimer -= Time.deltaTime;
        if(spawnRecipieTimer <= 0f)
        {
            spawnRecipieTimer = spawnRecipieTimerMax;

            if(waitingRecepieSOList.Count < waitingRecepieMax)
            {
                RecepieSO waitingRecepieSO = recepieListSO.recepieSOList[UnityEngine.Random.Range(0, recepieListSO.recepieSOList.Count)];
                
                waitingRecepieSOList.Add(waitingRecepieSO);

                OnRecipeSpawned?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    public void DeliverRecipe(PlateKitchenObject plateKitchenObject)
    {
        for (int i = 0; i < waitingRecepieSOList.Count; i++)
        {
            RecepieSO waitingRecepieSO = waitingRecepieSOList[i];
            if(waitingRecepieSO.kitchenObjectSOList.Count == plateKitchenObject.GetKitchenObjectSOList().Count)
            {
                //Has same number of Ingridients
                bool plateContentsMatchesRecipe = true;

                foreach(KitchenObjectSO recipieKitchenObjectSO in waitingRecepieSO.kitchenObjectSOList)
                {
                    //Cyceling all ingridients in recepie
                    bool ingredientFound = false;

                    foreach (KitchenObjectSO plateKitchenObjectSO in plateKitchenObject.GetKitchenObjectSOList())
                    {
                        //Cyceling all ingridients in Plate
                        if(plateKitchenObjectSO == recipieKitchenObjectSO)
                        {
                            //Ingridients mach
                            ingredientFound = true;
                            break;

                        }
                    }
                    if (!ingredientFound)
                    {
                        //This recipe ingredient was not found on plate
                        plateContentsMatchesRecipe = false;
                    }

                }

                if(plateContentsMatchesRecipe)
                {
                    //Player delivered the correct recipe!

                    succesfullRecepiesAmount++;

                    waitingRecepieSOList.RemoveAt(i);

                    OnRecipeCompleted?.Invoke(this, EventArgs.Empty);
                    OnRecipeSucces?.Invoke(this, EventArgs.Empty);

                    return;
                }

            }
        }

        //No matches found
        //player didnt deliver correct recipe
        OnRecipeFailed?.Invoke(this, EventArgs.Empty);
 

    }

    public List<RecepieSO> GetWaitingRecipeSOList()
    {
        return waitingRecepieSOList;
    }

    public int GetSuccesfullRecepiesAmount()
    {
        return succesfullRecepiesAmount;
    }

}
