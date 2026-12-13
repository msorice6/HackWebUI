using System;
using Unity.VisualScripting;
using UnityEngine;
public class MainMail : MonoBehaviour
{
    //public static BankAccount[] accounts = new BankAccount[0];
    public Mails mailsSent = new Mails();
    public Mails mailsReceived = new Mails();
    private int c;
    
    void Awake()
    {
        c = 0; 
        // mail sent
        (string mail, string content)[] entries = new (string, string)[]
        {
            ("victor.reynolds@gmail.com", "this is a good bank account website"),
            ("alice.johnson@gmail.com", "this is a good bank account website"),
            ("bob.martinez@yahoo.com", "this is a good bank account website"),
            ("carol.white@outlook.com", "this is a good bank account website"),
            ("david.kim@icloud.com", "this is a good bank account website"),
            ("emma.davis@hotmail.com", "this is a good bank account website"),
            ("frank.miller@proton.me", "this is a good bank account website"),
            ("grace.lee@gmail.com", "this is a good bank account website"),
            ("henry.wilson@aol.com", "this is a good bank account website"),
            ("isabella.moore@gmail.com", "this is a good bank account website"),
            
            ("jack.taylor@yahoo.com", "this is a good bank account website"),
            ("kate.anderson@outlook.com", "this is a good bank account website"),
            ("liam.thomas@gmail.com", "this is a good bank account website"),
            ("mia.jackson@icloud.com", "this is a good bank account website"),
            ("noah.harris@hotmail.com", "this is a good bank account website"),
            ("olivia.clark@gmail.com", "this is a good bank account website"),
            ("paul.lewis@yahoo.com", "this is a good bank account website"),
            ("quinn.robinson@proton.me", "this is a good bank account website"),
            ("rachel.walker@gmail.com", "this is a good bank account website"),
            ("sam.young@outlook.com", "this is a good bank account website"),
            
            ("tina.allen@aol.com", "this is a good bank account website"),
            ("umar.patel@gmail.com", "this is a good bank account website"),
            ("vera.king@yahoo.com", "this is a good bank account website"),
            ("will.scott@icloud.com", "this is a good bank account website"),
            ("xena.green@hotmail.com", "this is a good bank account website"),
            ("yusuf.baker@gmail.com", "this is a good bank account website"),
            ("zoe.adams@gmail.com", "this is a good bank account website"),
            ("aaron.nelson@outlook.com", "this is a good bank account website"),
            ("bella.carter@yahoo.com", "this is a good bank account website"),
            ("caleb.mitchell@gmail.com", "this is a good bank account website"),
            
            ("diana.perez@proton.me", "this is a good bank account website"),
            ("ethan.roberts@icloud.com", "this is a good bank account website"),
            ("fiona.turner@gmail.com", "this is a good bank account website"),
            ("george.phillips@aol.com", "this is a good bank account website"),
            ("hannah.campbell@hotmail.com", "this is a good bank account website"),
            ("ivan.parker@gmail.com", "this is a good bank account website"),
            ("julia.evans@yahoo.com", "this is a good bank account website"),
            ("kevin.edwards@outlook.com", "this is a good bank account website"),
            ("laura.collins@gmail.com", "this is a good bank account website"),
            ("mason.stewart@icloud.com", "this is a good bank account website"),
            
            ("nina.sanchez@gmail.com", "this is a good bank account website"),
            ("omar.morris@yahoo.com", "this is a good bank account website"),
            ("paula.rogers@hotmail.com", "this is a good bank account website"),
            ("quentin.reed@proton.me", "this is a good bank account website"),
            ("rosa.cook@gmail.com", "this is a good bank account website"),
            ("steven.morgan@outlook.com", "this is a good bank account website"),
            ("tara.bell@aol.com", "this is a good bank account website"),
            ("uri.murphy@gmail.com", "this is a good bank account website"),
            ("vanessa.bailey@yahoo.com", "this is a good bank account website"),
            ("walter.rivera@icloud.com", "this is a good bank account website"),
            
            ("xiomara.cooper@gmail.com", "this is a good bank account website"),
            ("yale.richardson@hotmail.com", "this is a good bank account website"),
            ("zelda.cox@gmail.com", "this is a good bank account website"),
            ("adam.howard@outlook.com", "this is a good bank account website"),
            ("bianca.ward@yahoo.com", "this is a good bank account website"),
            ("carlos.torres@gmail.com", "this is a good bank account website"),
            ("daphne.peterson@proton.me", "this is a good bank account website"),
            ("eli.gray@icloud.com", "this is a good bank account website"),
            ("faith.ramirez@gmail.com", "this is a good bank account website"),
            ("gavin.james@aol.com", "this is a good bank account website"),
            
            ("helen.watson@hotmail.com", "this is a good bank account website"),
            ("ian.brooks@gmail.com", "this is a good bank account website"),
            ("jade.kelly@yahoo.com", "this is a good bank account website"),
            ("kyle.sanders@outlook.com", "this is a good bank account website"),
            ("lily.price@gmail.com", "this is a good bank account website"),
            ("marcus.bennett@icloud.com", "this is a good bank account website"),
            ("nadia.wood@gmail.com", "this is a good bank account website"),
            ("oscar.barnes@proton.me", "this is a good bank account website"),
            ("penny.ross@yahoo.com", "this is a good bank account website"),
            ("quincy.henderson@gmail.com", "this is a good bank account website"),
            
            ("rebecca.coleman@hotmail.com", "this is a good bank account website"),
            ("simon.jenkins@outlook.com", "this is a good bank account website"),
            ("tessa.perry@gmail.com", "this is a good bank account website"),
            ("ulysses.powell@aol.com", "this is a good bank account website"),
            ("violet.long@gmail.com", "this is a good bank account website"),
            ("wyatt.patterson@yahoo.com", "this is a good bank account website"),
            ("xander.hughes@icloud.com", "this is a good bank account website"),
            ("yasmin.flores@gmail.com", "this is a good bank account website"),
            ("zach.washington@outlook.com", "this is a good bank account website"),
            ("amber.butler@gmail.com", "this is a good bank account website"),
            
            ("blake.simmons@proton.me", "this is a good bank account website"),
            ("chloe.foster@yahoo.com", "this is a good bank account website"),
            ("derek.gonzales@gmail.com", "this is a good bank account website"),
            ("elena.bryant@hotmail.com", "this is a good bank account website"),
            ("felix.alexander@icloud.com", "this is a good bank account website"),
            ("gemma.russell@gmail.com", "this is a good bank account website"),
            ("hugo.griffin@aol.com", "this is a good bank account website"),
            ("iris.diaz@outlook.com", "this is a good bank account website"),
            ("joel.hayes@gmail.com", "this is a good bank account website"),
            ("kendra.myers@yahoo.com", "this is a good bank account website"),
            
            ("leo.ford@gmail.com", "this is a good bank account website"),
            ("maya.hamilton@proton.me", "this is a good bank account website"),
            ("nathan.graham@icloud.com", "this is a good bank account website"),
            ("olive.sullivan@gmail.com", "this is a good bank account website"),
            ("peter.wallace@hotmail.com", "this is a good bank account website"),
            ("queenie.woods@gmail.com", "this is a good bank account website"),
            ("ryan.cole@outlook.com", "this is a good bank account website"),
            ("sophia.west@yahoo.com", "this is a good bank account website"),
            ("tobias.jordan@gmail.com", "this is a good bank account website"),
            ("ursula.owens@aol.com", "this is a good bank account website")
            
        };

        foreach (var entry in entries)
        {
            mailsSent.Add(new MailAccount(entry.mail, entry.content));
        }
        
        // mail received
        (string mail, string content)[] entriesReceived = new (string, string)[]
        {
            ("victor.reynolds@gmail.com", "not giving u anything"),
            ("alice.johnson@gmail.com", "who are you?"),
            ("isabella.moore@gmail.com", "this is my pass: Positivo"),
        };
        foreach (var entry in entriesReceived)
        {
            mailsReceived.Add(new MailAccount(entry.mail, entry.content));
        }

    }
    
    public MailAccount GetMailSent(int index)
    {
        return mailsSent.GetMailAccount(index);
    }
    
    public MailAccount GetMailReceived(int index)
    {
        return mailsReceived.GetMailAccount(index);
    }

}

/*
 *             ("alice.johnson@gmail.com", "this is a good bank account website"),
   ("bob.martinez@yahoo.com", "this is a good bank account website"),
   ("carol.white@outlook.com", "this is a good bank account website"),
   ("david.kim@icloud.com", "this is a good bank account website"),
   ("emma.davis@hotmail.com", "this is a good bank account website"),
   ("frank.miller@proton.me", "this is a good bank account website"),
   ("grace.lee@gmail.com", "this is a good bank account website"),
   ("henry.wilson@aol.com", "this is a good bank account website"),
   ("isabella.moore@gmail.com", "this is a good bank account website"),
   ("jack.taylor@yahoo.com", "this is a good bank account website"),
   ("kate.anderson@outlook.com", "this is a good bank account website"),
   ("liam.thomas@gmail.com", "this is a good bank account website"),
   ("mia.jackson@icloud.com", "this is a good bank account website"),
   ("noah.harris@hotmail.com", "this is a good bank account website"),
   ("olivia.clark@gmail.com", "this is a good bank account website"),
   ("paul.lewis@yahoo.com", "this is a good bank account website"),
   ("quinn.robinson@proton.me", "this is a good bank account website"),
   ("rachel.walker@gmail.com", "this is a good bank account website"),
   ("sam.young@outlook.com", "this is a good bank account website"),
   ("tina.allen@aol.com", "this is a good bank account website"),
   ("umar.patel@gmail.com", "this is a good bank account website"),
   ("vera.king@yahoo.com", "this is a good bank account website"),
   ("will.scott@icloud.com", "this is a good bank account website"),
   ("xena.green@hotmail.com", "this is a good bank account website"),
   ("yusuf.baker@gmail.com", "this is a good bank account website"),
   ("zoe.adams@gmail.com", "this is a good bank account website"),
   ("aaron.nelson@outlook.com", "this is a good bank account website"),
   ("bella.carter@yahoo.com", "this is a good bank account website"),
   ("caleb.mitchell@gmail.com", "this is a good bank account website"),
   ("diana.perez@proton.me", "this is a good bank account website"),
   ("ethan.roberts@icloud.com", "this is a good bank account website"),
   ("fiona.turner@gmail.com", "this is a good bank account website"),
   ("george.phillips@aol.com", "this is a good bank account website"),
   ("hannah.campbell@hotmail.com", "this is a good bank account website"),
   ("ivan.parker@gmail.com", "this is a good bank account website"),
   ("julia.evans@yahoo.com", "this is a good bank account website"),
   ("kevin.edwards@outlook.com", "this is a good bank account website"),
   ("laura.collins@gmail.com", "this is a good bank account website"),
   ("mason.stewart@icloud.com", "this is a good bank account website"),
   ("nina.sanchez@gmail.com", "this is a good bank account website"),
   ("omar.morris@yahoo.com", "this is a good bank account website"),
   ("paula.rogers@hotmail.com", "this is a good bank account website"),
   ("quentin.reed@proton.me", "this is a good bank account website"),
   ("rosa.cook@gmail.com", "this is a good bank account website"),
   ("steven.morgan@outlook.com", "this is a good bank account website"),
   ("tara.bell@aol.com", "this is a good bank account website"),
   ("uri.murphy@gmail.com", "this is a good bank account website"),
   ("vanessa.bailey@yahoo.com", "this is a good bank account website"),
   ("walter.rivera@icloud.com", "this is a good bank account website"),
   ("xiomara.cooper@gmail.com", "this is a good bank account website"),
   ("yale.richardson@hotmail.com", "this is a good bank account website"),
   ("zelda.cox@gmail.com", "this is a good bank account website"),
   ("adam.howard@outlook.com", "this is a good bank account website"),
   ("bianca.ward@yahoo.com", "this is a good bank account website"),
   ("carlos.torres@gmail.com", "this is a good bank account website"),
   ("daphne.peterson@proton.me", "this is a good bank account website"),
   ("eli.gray@icloud.com", "this is a good bank account website"),
   ("faith.ramirez@gmail.com", "this is a good bank account website"),
   ("gavin.james@aol.com", "this is a good bank account website"),
   ("helen.watson@hotmail.com", "this is a good bank account website"),
   ("ian.brooks@gmail.com", "this is a good bank account website"),
   ("jade.kelly@yahoo.com", "this is a good bank account website"),
   ("kyle.sanders@outlook.com", "this is a good bank account website"),
   ("lily.price@gmail.com", "this is a good bank account website"),
   ("marcus.bennett@icloud.com", "this is a good bank account website"),
   ("nadia.wood@gmail.com", "this is a good bank account website"),
   ("oscar.barnes@proton.me", "this is a good bank account website"),
   ("penny.ross@yahoo.com", "this is a good bank account website"),
   ("quincy.henderson@gmail.com", "this is a good bank account website"),
   ("rebecca.coleman@hotmail.com", "this is a good bank account website"),
   ("simon.jenkins@outlook.com", "this is a good bank account website"),
   ("tessa.perry@gmail.com", "this is a good bank account website"),
   ("ulysses.powell@aol.com", "this is a good bank account website"),
   ("violet.long@gmail.com", "this is a good bank account website"),
   ("wyatt.patterson@yahoo.com", "this is a good bank account website"),
   ("xander.hughes@icloud.com", "this is a good bank account website"),
   ("yasmin.flores@gmail.com", "this is a good bank account website"),
   ("zach.washington@outlook.com", "this is a good bank account website"),
   ("amber.butler@gmail.com", "this is a good bank account website"),
   ("blake.simmons@proton.me", "this is a good bank account website"),
   ("chloe.foster@yahoo.com", "this is a good bank account website"),
   ("derek.gonzales@gmail.com", "this is a good bank account website"),
   ("elena.bryant@hotmail.com", "this is a good bank account website"),
   ("felix.alexander@icloud.com", "this is a good bank account website"),
   ("gemma.russell@gmail.com", "this is a good bank account website"),
   ("hugo.griffin@aol.com", "this is a good bank account website"),
   ("iris.diaz@outlook.com", "this is a good bank account website"),
   ("joel.hayes@gmail.com", "this is a good bank account website"),
   ("kendra.myers@yahoo.com", "this is a good bank account website"),
   ("leo.ford@gmail.com", "this is a good bank account website"),
   ("maya.hamilton@proton.me", "this is a good bank account website"),
   ("nathan.graham@icloud.com", "this is a good bank account website"),
   ("olive.sullivan@gmail.com", "this is a good bank account website"),
   ("peter.wallace@hotmail.com", "this is a good bank account website"),
   ("queenie.woods@gmail.com", "this is a good bank account website"),
   ("ryan.cole@outlook.com", "this is a good bank account website"),
   ("sophia.west@yahoo.com", "this is a good bank account website"),
   ("tobias.jordan@gmail.com", "this is a good bank account website"),
   ("ursula.owens@aol.com", "this is a good bank account website"),
   ("victor.reynolds@gmail.com", "this is a good bank account website")

*/