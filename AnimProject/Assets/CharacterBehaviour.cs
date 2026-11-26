using UnityEngine;

public class CharacterBehaviour : MonoBehaviour
{
    public bool isRagdoll = false;
    public Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isRagdoll = false;
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnRagdoll()
    {
        if (!isRagdoll)
        {
            animator.enabled = false;
            isRagdoll = true;
        }
        else
        {
            animator.enabled = true;
            isRagdoll = false;
        }

    }
}
