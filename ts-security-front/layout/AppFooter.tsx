/* eslint-disable @next/next/no-img-element */

import React, { useContext } from 'react';
import { LayoutContext } from './context/layoutcontext';

const AppFooter = () => {
    const { layoutConfig } = useContext(LayoutContext);

    return (
        <div className="layout-footer">
            <div className="flex ml-auto flex items-center" style={{ color: '#0769a8' }}>
                <img src={`/layout/images/logo-ts.jpg`} alt="Logo" height="25" className="mr-2" />
            </div>
        </div>
    );
};

export default AppFooter;
