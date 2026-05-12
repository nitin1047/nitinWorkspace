import React from "react";
import PropTypes from "prop-types";
import Greet from "./Greet";

function TestPropTypes() {
    return (
        <div>
            <h1>PropTypes Test</h1>

            {/* ✅ Valid - should work without warning */}
            <Greet UserName="John" />

            {/* ❌ Invalid - should show warning in console */}
            <Greet UserName={123} />

            {/* ❌ Invalid - should show warning */}
            <Greet UserName={true} />
        </div>
    );
}

export default TestPropTypes;