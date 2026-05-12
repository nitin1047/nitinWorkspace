import React from "react"
import PropTypes from "prop-types";
function Header() {
    return <h1>Welcome to My Site</h1>;
}

function Footer() {
    return <p>© 2024 My Company</p>;
}

function Greet({ UserName }) {

    return (
        <div>
            <Header />
            <h2>Hello, {UserName}</h2>
            <Footer />
        </div>
    );
}
//const Greet = ({ UserName }) => {

//    return <div>
//        <Header />
//        <h2>Hello, {UserName}</h2>
//        <Footer />
//    </div>
//};

Greet.propTypes = {
    UserName: PropTypes.string
}



export default Greet