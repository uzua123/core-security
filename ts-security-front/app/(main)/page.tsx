/* eslint-disable @next/next/no-img-element */
'use client';
import DashboardUno from '../modules/dashboards/components/dashboard-uno';
import AuthGuard from '../guards/AuthGuard';

const Dashboard = () => {
    return (
        <AuthGuard requiredPath="/">
            <DashboardUno></DashboardUno>
        </AuthGuard>
    );
};

export default Dashboard;
