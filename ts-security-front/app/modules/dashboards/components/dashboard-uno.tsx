/* eslint-disable @next/next/no-img-element */
'use client';
import { Chart } from 'primereact/chart';
import React, { useContext, useEffect, useState } from 'react';
import { ChartData, ChartOptions } from 'chart.js';
import { LayoutContext } from '@/layout/context/layoutcontext';
import { DashboardResumen, PorcentajeUsoAplicacion } from '../interfaces/dashboard.interface';
import { useDashboardPorcentajeUsoAplicaciones, useDashboardResumen, useDashboardUsuariosActivosAnual } from '../hooks/dashboard.hook';
import { Skeleton } from 'primereact/skeleton';

const DashboardUno = () => {
    const [resumen, setResumen] = useState<DashboardResumen>({} as DashboardResumen);
    const [lineData, setLineData] = useState<ChartData<'line'>>({
        labels: [],
        datasets: []
    });
    const [usoAplicaciones, setUsoAplicaciones] = useState<PorcentajeUsoAplicacion[]>([]);

    const [lineOptions, setLineOptions] = useState<ChartOptions>({});
    const { layoutConfig } = useContext(LayoutContext);

    const applyLightTheme = () => {
        const lineOptions: ChartOptions = {
            responsive: true,
            plugins: {
                legend: {
                    labels: {
                        color: '#495057'
                    }
                }
            },
            scales: {
                x: {
                    ticks: {
                        color: '#495057'
                    },
                    grid: {
                        color: '#ebedef'
                    }
                },
                y: {
                    ticks: {
                        color: '#495057'
                    },
                    grid: {
                        color: '#ebedef'
                    }
                }
            }
        };

        setLineOptions(lineOptions);
    };

    useEffect(() => {
        if (layoutConfig.colorScheme === 'light') {
            applyLightTheme();
        }
    }, [layoutConfig.colorScheme]);

    const [firstLoad, setFirstLoad] = useState<boolean>(true);
    const [anio, setAnio] = useState<number>(0);
    const { data: dataResumen, isLoading: isLoadingResumen } = useDashboardResumen(firstLoad);
    const { data: dataUsuariosActivos, isLoading: isLoadingUsuariosActivos } = useDashboardUsuariosActivosAnual(firstLoad);
    const { data: dataPorcentajeUso, isLoading: isLoadingPorcentajeUso } = useDashboardPorcentajeUsoAplicaciones(firstLoad);

    useEffect(() => {
        if (!isLoadingResumen && dataResumen) {
            setResumen(dataResumen.data);
        }
    }, [dataResumen, isLoadingResumen]);

    useEffect(() => {
        if (!isLoadingUsuariosActivos && dataUsuariosActivos) {
            const usuariosActivos = dataUsuariosActivos.data;
            setAnio(usuariosActivos.anio);
            const labels = usuariosActivos.meses.map((x) => x.mes);
            const data = usuariosActivos.meses.map((x) => x.total);

            setLineData({
                labels,
                datasets: [
                    {
                        label: 'Usuarios Activos',
                        data,
                        fill: false,
                        backgroundColor: '#00bb7e',
                        borderColor: '#00bb7e',
                        tension: 0.4
                    }
                ]
            });
        }

        if (!isLoadingResumen && !isLoadingUsuariosActivos) {
            setFirstLoad(false);
        }
    }, [dataUsuariosActivos, isLoadingUsuariosActivos, isLoadingResumen]);

    useEffect(() => {
        if (!isLoadingPorcentajeUso && dataPorcentajeUso) {
            setUsoAplicaciones(dataPorcentajeUso.data);
        }
    }, [dataPorcentajeUso, isLoadingPorcentajeUso]);

    return (
        <div className="grid">
            <div className="col-12 lg:col-6 xl:col-3">
                <div className="card mb-0 shadow-2">
                    {isLoadingResumen ? (
                        <div className="flex justify-content-between mb-3">
                            <div className="w-full">
                                <Skeleton width="60%" className="mb-3" />
                                <Skeleton width="40%" height="1.5rem" />
                            </div>
                            <Skeleton width="2.5rem" height="2.5rem" borderRadius="0.75rem" />
                        </div>
                    ) : (
                        <div className="flex justify-content-between mb-3">
                            <div>
                                <span className="block text-500 font-medium mb-3">Empresas</span>
                                <div className="text-900 font-medium text-xl">{resumen.totalEmpresas}</div>
                            </div>
                            <div className="flex align-items-center justify-content-center bg-blue-100 border-round" style={{ width: '2.5rem', height: '2.5rem' }}>
                                <i className="pi pi-building text-blue-500 text-xl" />
                            </div>
                        </div>
                    )}
                </div>
            </div>

            <div className="col-12 lg:col-6 xl:col-3">
                <div className="card mb-0 shadow-2">
                    {isLoadingResumen ? (
                        <div className="flex justify-content-between mb-3">
                            <div className="w-full">
                                <Skeleton width="60%" className="mb-3" />
                                <Skeleton width="40%" height="1.5rem" />
                            </div>
                            <Skeleton width="2.5rem" height="2.5rem" borderRadius="0.75rem" />
                        </div>
                    ) : (
                        <div className="flex justify-content-between mb-3">
                            <div>
                                <span className="block text-500 font-medium mb-3">Aplicaciones</span>
                                <div className="text-900 font-medium text-xl">{resumen.totalAplicaciones}</div>
                            </div>
                            <div className="flex align-items-center justify-content-center bg-orange-100 border-round" style={{ width: '2.5rem', height: '2.5rem' }}>
                                <i className="pi pi-th-large text-orange-500 text-xl" />
                            </div>
                        </div>
                    )}
                </div>
            </div>

            <div className="col-12 lg:col-6 xl:col-3">
                <div className="card mb-0 shadow-2">
                    {isLoadingResumen ? (
                        <div className="flex justify-content-between mb-3">
                            <div className="w-full">
                                <Skeleton width="60%" className="mb-3" />
                                <Skeleton width="40%" height="1.5rem" />
                            </div>
                            <Skeleton width="2.5rem" height="2.5rem" borderRadius="0.75rem" />
                        </div>
                    ) : (
                        <div className="flex justify-content-between mb-3">
                            <div>
                                <span className="block text-500 font-medium mb-3">Roles</span>
                                <div className="text-900 font-medium text-xl">{resumen.totalRoles}</div>
                            </div>
                            <div className="flex align-items-center justify-content-center bg-cyan-100 border-round" style={{ width: '2.5rem', height: '2.5rem' }}>
                                <i className="pi pi-id-card text-cyan-500 text-xl" />
                            </div>
                        </div>
                    )}
                </div>
            </div>

            <div className="col-12 lg:col-6 xl:col-3">
                <div className="card mb-0 shadow-2">
                    {isLoadingResumen ? (
                        <div className="flex justify-content-between mb-3">
                            <div className="w-full">
                                <Skeleton width="60%" className="mb-3" />
                                <Skeleton width="40%" height="1.5rem" />
                            </div>
                            <Skeleton width="2.5rem" height="2.5rem" borderRadius="0.75rem" />
                        </div>
                    ) : (
                        <div className="flex justify-content-between mb-3">
                            <div>
                                <span className="block text-500 font-medium mb-3">Usuarios</span>
                                <div className="text-900 font-medium text-xl">{resumen.totalUsuarios}</div>
                            </div>
                            <div className="flex align-items-center justify-content-center bg-purple-100 border-round" style={{ width: '2.5rem', height: '2.5rem' }}>
                                <i className="pi pi-users text-purple-500 text-xl" />
                            </div>
                        </div>
                    )}
                </div>
            </div>

            <div className="col-12 xl:col-6">
                <div className="card shadow-2">
                    {isLoadingPorcentajeUso ? (
                        <>
                            <div className="flex justify-content-between align-items-center mb-5">
                                <Skeleton width="60%" height="2rem" />
                            </div>
                            <ul className="list-none p-0 m-0">
                                {[...Array(5)].map((_, idx) => (
                                    <li key={idx} className="flex flex-column md:flex-row md:align-items-center md:justify-content-between mb-4">
                                        <div>
                                            <Skeleton width="10rem" className="mb-2" />
                                            <Skeleton width="8rem" height="1rem" />
                                        </div>
                                        <div className="mt-2 md:mt-0 flex align-items-center">
                                            <Skeleton width="6rem" height="8px" borderRadius="8px" />
                                            <Skeleton width="2rem" height="1rem" className="ml-3" />
                                        </div>
                                    </li>
                                ))}
                            </ul>
                        </>
                    ) : (
                        <>
                            <div className="flex justify-content-between align-items-center mb-5">
                                <h5>Porcentaje de usuarios que utilizan la aplicación</h5>
                            </div>
                            <ul className="list-none p-0 m-0">
                                {usoAplicaciones.map((app, idx) => {
                                    const colors = ['bg-orange-500 text-orange-500', 'bg-cyan-500 text-cyan-500', 'bg-pink-500 text-pink-500', 'bg-green-500 text-green-500', 'bg-purple-500 text-purple-500', 'bg-teal-500 text-teal-500'];
                                    const color = colors[idx % colors.length];

                                    return (
                                        <li key={idx} className="flex flex-column md:flex-row md:align-items-center md:justify-content-between mb-4">
                                            <div>
                                                <span className="text-900 font-medium mr-2 mb-1 md:mb-0">{app.nombreAplicacion}</span>
                                                <div className="mt-1 text-600">{app.descripcion}</div>
                                            </div>
                                            <div className={`mt-2 md:mt-0 flex align-items-center ${app.porcentaje === 0 ? 'mr-2' : ''}`}>
                                                <div className="surface-300 border-round overflow-hidden w-10rem lg:w-6rem" style={{ height: '8px' }}>
                                                    <div className={`${color.split(' ')[0]} h-full`} style={{ width: `${app.porcentaje}%` }} />
                                                </div>
                                                <span className={`ml-3 font-medium ${color.split(' ')[1]}`}>%{app.porcentaje}</span>
                                            </div>
                                        </li>
                                    );
                                })}
                            </ul>
                        </>
                    )}
                </div>
            </div>

            <div className="col-12 xl:col-6">
                <div className="card shadow-2">
                    {isLoadingUsuariosActivos ? (
                        <>
                            <Skeleton width="50%" height="2rem" className="mb-3" />
                            <Skeleton width="100%" height="300px" />
                        </>
                    ) : (
                        <>
                            <h5>Cantidad de usuarios activos - {anio}</h5>
                            <Chart type="line" data={lineData} options={lineOptions} />
                        </>
                    )}
                </div>
            </div>
        </div>
    );
};

export default DashboardUno;
