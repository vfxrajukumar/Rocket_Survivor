using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    //PARAMETERS - for tuning,typically set in the editior
    //CACHE - e.g. refrence for readability or speed
    //STATE - private instance (member) variables

    [SerializeField] float mainThrust = 100f;
    [SerializeField] float rotationThrust = 100f;
    [SerializeField] AudioClip mainEngine;

    [SerializeField] ParticleSystem mainEngineParticles;
    [SerializeField] ParticleSystem leftThrusterParticles;
    [SerializeField] ParticleSystem rightThrusterParticles;
    

    Rigidbody rb;
    AudioSource audioSource;
    // Start is called before the first frame update
    void Start()
    {
    rb = GetComponent<Rigidbody>();
    audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
    ProcessThrust();
    ProcessRotation();
    }
    void ProcessThrust()
    {
            if (Input.GetKey(KeyCode.W))
            {
            startThrusting();
            }
            else
            {
            stopThrusting();    
            }
    }
    void ProcessRotation()
    {
            if (Input.GetKey(KeyCode.A))
            {
            RotateLeft();
            }
            else if (Input.GetKey(KeyCode.D))
            {
            RotateRight();
            }  
            else
            {
            stopRotation();
            } 
    }


    void startThrusting()
    {
        rb.AddRelativeForce(Vector3.up * mainThrust * Time.deltaTime);
            if (!audioSource.isPlaying)
            {
            audioSource.PlayOneShot(mainEngine);
            }
            if (!mainEngineParticles.isPlaying)
            {
            mainEngineParticles.Play();
            }
    }
    void stopThrusting()
    {
            audioSource.Stop();
            mainEngineParticles.Stop();
    }
    void RotateLeft()
    {
        ApplyRotaion(rotationThrust);
            if (!rightThrusterParticles.isPlaying)
            {
            rightThrusterParticles.Play();
            }
    }   
    void RotateRight()
    {
        ApplyRotaion(-rotationThrust);
            if (!leftThrusterParticles.isPlaying)
            {
            leftThrusterParticles.Play();
            }
    }
    void stopRotation()
    {
        rightThrusterParticles.Stop();
        leftThrusterParticles.Stop();
    }



    void ApplyRotaion(float rotationThisFrame)
    {
        rb.freezeRotation = true; // freezing rotation so that we can manually rotate.
        transform.Rotate(Vector3.forward * rotationThisFrame * Time.deltaTime);
        rb.freezeRotation = false; // unfreezing rotation so the physics system can take over.
    }


}
