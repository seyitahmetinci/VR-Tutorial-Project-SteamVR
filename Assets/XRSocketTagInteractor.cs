using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class XRSocketTagInteractor : XRSocketInteractor
{

    public string targetTag;
    
    override public bool CanHover(XRBaseInteractable interactable){
        return base.CanHover(interactable) && interactable.transform.tag == targetTag;
    }

    override public bool CanSelect(XRBaseInteractable interactable){
        return base.CanSelect(interactable) && interactable.transform.tag == targetTag;
    }
}
