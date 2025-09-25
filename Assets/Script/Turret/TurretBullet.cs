using UnityEngine;

public class TurretBullet : MonoBehaviour
{

    public BulletScripttableObject scripttableObject;
   
    

    public Rigidbody thisRigidbody;

    
    public Collider thisCollider;



    public Vector3 direction;
    private Vector3 previousPosition;
   
    void Start()
    {
        thisRigidbody = GetComponent<Rigidbody>();
       
        thisCollider = GetComponent<Collider>();
        previousPosition = transform.position;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        // thisRigidbody.AddForce(direction * scripttableObject.Speed);
        transform.rotation = Quaternion.LookRotation(thisRigidbody.linearVelocity);



        // CheckCollision(previousPosition);

        //  previousPosition = transform.position;
    }
    void CheckCollision(Vector3 prevPos)
    {
        RaycastHit hit;
        Vector3 direction = transform.position - prevPos;
        Ray ray = new Ray(prevPos, direction);
        float dist = Vector3.Distance(transform.position, prevPos);
        if (Physics.Raycast(ray, out hit, dist))
        {
            transform.position = hit.point;
            Quaternion rot = Quaternion.FromToRotation(Vector3.forward, hit.normal);
            Vector3 pos = hit.point;
            Instantiate(scripttableObject.impactPrefab, pos, rot);
            
            
                thisCollider.enabled = false;
               
                thisRigidbody.linearVelocity = Vector3.zero;
                gameObject.SetActive(false);
            

        }
    }

    void OnCollisionEnter(Collision collision)
    {
        IDamagable damageable = collision.gameObject.GetComponent<IDamagable>();
        if (damageable!=null)//collision.gameObject.tag != "FX"
        {
            ContactPoint contact = collision.contacts[0];
            Quaternion rot = Quaternion.FromToRotation(Vector3.forward, contact.normal);
            
            Vector3 pos = contact.point;
            Instantiate(scripttableObject.impactPrefab, pos, rot);
           // thisCollider.enabled = false;
           
            thisRigidbody.linearVelocity = Vector3.zero;
            gameObject.SetActive(false);

            damageable.Damage(scripttableObject.Damage);
        }
        if(collision.gameObject.tag != "FX")
        {
            ContactPoint contact = collision.contacts[0];
            Quaternion rot = Quaternion.FromToRotation(Vector3.forward, contact.normal);

            Vector3 pos = contact.point;
            Instantiate(scripttableObject.impactPrefab, pos, rot);
            // thisCollider.enabled = false;

            thisRigidbody.linearVelocity = Vector3.zero;
            gameObject.SetActive(false);
        }
    }

    
}
