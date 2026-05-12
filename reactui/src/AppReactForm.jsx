import React from "react";
import ReactDOM from "react-dom";
import Greet from "./Greet.jsx";
import IncreamentDecrement from "./IncreamentDecrement.jsx";


export class AppReactForm extends React.Component {
    state = { username: "", email: "" };
    items = ['Apple', 'Banana', 'Apple'];

    onFormSubmit = (event) => {
        event.preventDefault();
        this.setState({
            username: this.state.username + "abc",
            email: this.state.email
        });
    };

    render() {
        return (
            <div
                style={{
                    margin: "auto", marginTop: "20px",
                    textAlign: "center",
                }}
            >
                <form onSubmit={this.onFormSubmit}>
                    <label> Enter username: </label>
                    <input
                        type="text"
                        value={this.state.username}
                        onChange={(e) =>
                            this.setState((prev) => ({
                                ...prev,
                                username: e.target.value,
                            }))
                        }
                    />
                    <br />
                    <br />
                    <label>Enter Email Id:</label>
                    <input
                        type="email"
                        value={this.state.email}
                        onChange={(e) =>
                            this.setState((prev) => ({
                                ...prev,
                                email: e.target.value,
                            }))
                        }
                    ></input>
                    <br />
                    <br />
                    <input type="submit" value={
                        "Submit"} />
                </form>
                <br />
                <div>
                    Entered Value: {this.state.username}
                </div>
                
                <ul>
                    {this.items.map((item, index) => <li key={index}>{item}</li>)}
                </ul>
                <Greet UserName={12} />
                
                <IncreamentDecrement />
            </div>
        );
    }
}