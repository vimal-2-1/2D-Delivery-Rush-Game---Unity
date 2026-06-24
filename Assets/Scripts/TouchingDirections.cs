using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TouchingDirections : MonoBehaviour
{
    public ContactFilter2D castFilter;
    public float groundDistacnce = 0.05f;
    public float wallDistance = 0.2f;
    public float ceillingDistance = 0.05f;
    CapsuleCollider2D touchingCol;
    Animator animator;  

    RaycastHit2D[] groundHits = new RaycastHit2D[5];
    RaycastHit2D[] wallHits = new RaycastHit2D[5];
    RaycastHit2D[] ceillingHits = new RaycastHit2D[5];

   

    [SerializeField]
    private bool _isGrounded;
    public bool IsGrounded
    {
        get => _isGrounded;
        private set
        {
            if (_isGrounded != value)
            {
                _isGrounded = value;
                if (animator != null)
                    animator.SetBool(AnimationStrings.isGrounded, value);
            }
        }
    }

    [SerializeField]
    private bool _isOnWall;
    public bool IsOnWall
    {
        get => _isOnWall;
        private set
        {
            if (_isOnWall != value)
            {
                _isOnWall = value;
                if (animator != null)
                    animator.SetBool(AnimationStrings.isOnWall, value);
            }
        }
    }

    [SerializeField]
    private bool _isOnCeiling;
    private Vector2 wallCheckDirection => gameObject.transform.localScale.x > 0 ? Vector2.right : Vector2.left;
    public bool IsOnCeiling
    {
        get => _isOnCeiling;
        private set
        {
            if (_isOnCeiling != value)
            {
                _isOnCeiling = value;
                if (animator != null)
                    animator.SetBool(AnimationStrings.isOnCeiling, value);
            }
        }
    }

    private void Awake()
    {
        touchingCol = GetComponent<CapsuleCollider2D>();
        animator = GetComponent<Animator>();
    }

  
    // Update is called once per frame
    void Update()
    {
        IsGrounded = touchingCol.Cast(Vector2.down, castFilter, groundHits, groundDistacnce) > 0;
        IsOnWall = touchingCol.Cast(wallCheckDirection, castFilter, wallHits, wallDistance) > 0;  
        IsOnCeiling = touchingCol.Cast(Vector2.up, castFilter, ceillingHits, ceillingDistance) > 0;     
    }

}