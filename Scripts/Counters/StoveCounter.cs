using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static CuttingCounter;

public class StoveCounter : BaseCounter, IHasProgress
{

    public event EventHandler<IHasProgress.OnProgressChangedEventArgs> OnProgressChanged;

    public event EventHandler<OnStateChangedEventArgs> OnStateChanged;
    public class OnStateChangedEventArgs : EventArgs
    {
        public State state;
    }

    public enum State
    {
        Idle,
        Frying,
        Fried,
        Burned,
    }


    [SerializeField] private FryingRecepieSO[] fryingRecepieSOArray;
    [SerializeField] private BurningRecepieSO[] burningRecepieSOArray;

    private State state;
    private float fryingTimer;
    private float burningTimer;
    private FryingRecepieSO fryingRecepieSO;
    private BurningRecepieSO burningRecepieSO;

    private void Start()
    {
        state = State.Idle;
    }

    private void Update()
    {
        if (HasKitchenObject())
        {
            switch (state)
            {
                case State.Idle:
                    break;

                case State.Frying:

                    fryingTimer += Time.deltaTime;

                    OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs
                    {
                        progressNormalized = fryingTimer / fryingRecepieSO.fryingTimerMax

                    });

                    if (fryingTimer > fryingRecepieSO.fryingTimerMax)
                    {
                        //Fried
                        GetKitchenObject().DestroySelf();

                        KitchenObject.SpawnKitchenObject(fryingRecepieSO.output, this);

                        Debug.Log("Fried");

                        state = State.Fried;
                        burningTimer = 0f;
                        burningRecepieSO = GetBurningRecepieSOWithInput(GetKitchenObject().GetKitchenObjectSO());

                        OnStateChanged?.Invoke(this, new OnStateChangedEventArgs
                        {
                            state =state
                        });

                        
                    }
                    break;

                case State.Fried:

                    burningTimer += Time.deltaTime;

                    OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs
                    {
                        progressNormalized = burningTimer / burningRecepieSO.burningTimerMax

                    });

                    if (burningTimer > burningRecepieSO.burningTimerMax)
                    {
                        //Fried
                        GetKitchenObject().DestroySelf();

                        KitchenObject.SpawnKitchenObject(burningRecepieSO.output, this);


                        Debug.Log("Burned");

                        state = State.Burned;

                        OnStateChanged?.Invoke(this, new OnStateChangedEventArgs
                        {
                            state = state
                        });

                        OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs
                        {
                            progressNormalized = 0f

                        });

                    }
                    break;
                    
                case State.Burned:
                    break;
            }
        }

    }


    public override void Interact(Player player)
    {
        if (!HasKitchenObject())
        {
            //There is no KitchenObject
            if (player.HasKitchenObject())
            {
                //Player carrying something
                if (HasRecepieWithInput(player.GetKitchenObject().GetKitchenObjectSO()))
                {
                    //Player is carrying something that can be Fried
                    player.GetKitchenObject().SetKitchenObjectParent(this);

                    fryingRecepieSO = GetFryingRecepieSOWithInput(GetKitchenObject().GetKitchenObjectSO());

                    state = State.Frying;
                    fryingTimer = 0f;

                    OnStateChanged?.Invoke(this, new OnStateChangedEventArgs
                    {
                        state = state
                    });

                    OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs
                    {
                        progressNormalized = fryingTimer / fryingRecepieSO.fryingTimerMax

                    }) ;



                }
            }
            else
            {
                //Player not carrying anything
            }
        }
        else
        {
            //There is KitchenObject
            if (player.HasKitchenObject())
            {
                //Player is carrying something
                if (player.GetKitchenObject().TryGetPlate(out PlateKitchenObject plateKitchenObject))
                {
                    //Player is holding a Plate
                    if (plateKitchenObject.TryAddIngredient(GetKitchenObject().GetKitchenObjectSO()))
                    {
                        GetKitchenObject().DestroySelf();

                        state = State.Idle;

                        OnStateChanged?.Invoke(this, new OnStateChangedEventArgs
                        {
                            state = state
                        });

                        OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs
                        {
                            progressNormalized = 0f

                        });
                    }
                }
            }
            else
            {
                //Player is not carrying anything
                GetKitchenObject().SetKitchenObjectParent(player);

                state = State.Idle;

                OnStateChanged?.Invoke(this, new OnStateChangedEventArgs
                {
                    state = state
                });

                OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs
                {
                    progressNormalized = 0f

                });

            }
        }
    }

    private bool HasRecepieWithInput(KitchenObjectSO inputKitchenObjectSO)
    {
        FryingRecepieSO fryingRecepieSO = GetFryingRecepieSOWithInput(inputKitchenObjectSO);
        return fryingRecepieSO != null;

    }

    private KitchenObjectSO GetOutPutForInput(KitchenObjectSO inputKitchenObjectSO)
    {
        FryingRecepieSO fryingRecepieSO = GetFryingRecepieSOWithInput(inputKitchenObjectSO);

        if (fryingRecepieSO != null)
        {
            return fryingRecepieSO.output;
        }
        else
        {
            return null;
        }
    }

    private FryingRecepieSO GetFryingRecepieSOWithInput(KitchenObjectSO inputKitchenObjectSO)
    {
        foreach (FryingRecepieSO fryingRecepieSO in fryingRecepieSOArray)
        {
            if (fryingRecepieSO.input == inputKitchenObjectSO)
            {
                return fryingRecepieSO;
            }
        }
        return null;
    }

    private BurningRecepieSO GetBurningRecepieSOWithInput(KitchenObjectSO inputKitchenObjectSO)
    {
        foreach (BurningRecepieSO burningRecepieSO in burningRecepieSOArray)
        {
            if (burningRecepieSO.input == inputKitchenObjectSO)
            {
                return burningRecepieSO;
            }
        }
        return null;
    }

}
