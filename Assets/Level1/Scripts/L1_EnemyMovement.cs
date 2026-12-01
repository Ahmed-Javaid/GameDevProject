using UnityEngine;

public class L1_EnemyMovement : MonoBehaviour
{
    public Transform A;
    public Transform B;
    public Transform scale;
    public Transform target;//in which direction is the grumblebug is moving
    public float movespeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    { //In the start,move towards the A point
        target = A;
       
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    //this function causes Grumblebug to move between A and B
    private void FixedUpdate()
    {
        //this causes the Enemy to move towards the target
        this.transform.position = 
            Vector2.MoveTowards(this.transform.position, 
            target.transform.position, movespeed * Time.fixedDeltaTime);
        //if the enemy is close to target than target is set to other point 
        if(Mathf.Abs(this.transform.position.x - target.transform.position.x)
            < 0.1f )
        {
            if(target == A)
                target = B;
            else
                target = A;
            scale=transform;
            //this causes the grumble bug to turn his face to other side when it reaches the target
            scale.localScale=new Vector3(scale.transform.localScale.x*-1,scale.transform.localScale.y,1);
        }

    }
    
}
