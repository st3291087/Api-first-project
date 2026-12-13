const progress = document.querySelector("progress")
const title = document.querySelector(".title")
const changedatail = document.querySelector(".changedatail")


// the server returns: { id, firstName, lastName, email } (no password)
const currentUser = JSON.parse(sessionStorage.getItem("currentUser"))
const use_name = currentUser.firstName
const use_lname = currentUser.lastName
const use_email = currentUser.email
const id = currentUser.id
title.textContent = "Hi   " + use_name


const changedatails = () => {
    changedatail.style.display = "block"
    document.querySelector("#name").value = use_name
    document.querySelector("#last_name").value = use_lname
    document.querySelector("#email").value = use_email
    // the password is not returned from the server - the user must type it again
    document.querySelector("#password").value = ""
}
const Put = async () => {

    const FirstName = document.querySelector("#name").value
    const LastName = document.querySelector("#last_name").value
    const Email = document.querySelector("#email").value
    const Password = document.querySelector("#password").value

    if (!Password) {
        alert("please enter your password")
        return
    }

    // field names must match UserDTORequest on the server
    const user = {
        FirstName,
        LastName,
        Email,
        Password
    }
    try {
        const response = await fetch(`api/Users/${id}`, {
            method: 'PUT',
            headers: {

                'Content-Type': 'application/json'
            },
            body: JSON.stringify(user)
        });
      
        if (response.ok) {
            // keep the saved user up to date
            sessionStorage.setItem("currentUser", JSON.stringify({ id, firstName: FirstName, lastName: LastName, email: Email }))
            title.textContent = "Hi   " + FirstName
            alert("you changes are succside")

        }
        else {
            throw Error("your changes was failed");

        }
       
    }
    catch (e) {
        alert(e.message)


    }
}
 const ValidPass = async () => {

     const password = document.querySelector("#password").value;
     //const progress = document.querySelector("#prog")

     try {
         const response = await fetch('api/Pass/ValidPass', {
             method: 'POST',
             headers: {

                 'Content-Type': 'application/json'
             },
             body: JSON.stringify(password)
         });


         if (response.ok) {
             const userResponse = await response.json();
             progress.value = userResponse


             if (userResponse < 2) {

                 alert("your password is weak")
             }
             else {
                 alert("your password is good")
             }
         }
         else {
             throw Error("your sign is failed")
         }


     }
     catch (e) {
         alert(e.message)


     }
 }