import React from 'react';
import { Paginator } from 'primereact/paginator';
import { Dropdown } from 'primereact/dropdown';

interface PaginatorChangeEvent {
    first: number;
    rows: number;
    page: number;
    pageCount: number;
}

interface GenericPaginatorProps {
    first: number;
    rows: number;
    totalRecords: number;
    onPageChange: (event: PaginatorChangeEvent) => void;
    className?: string;
}

const dropdownOptions = [
    { label: 10, value: 10 },
    { label: 20, value: 20 },
    { label: 30, value: 30 }
];

const paginatorTemplate = {
    layout: 'RowsPerPageDropdown CurrentPageReport PrevPageLink NextPageLink',
    RowsPerPageDropdown: (options: any) => (
        <React.Fragment>
            <span className="mx-1" style={{ color: 'var(--text-color)', userSelect: 'none' }}>
                Registros por página:
            </span>
            <Dropdown
                value={options.value}
                options={dropdownOptions}
                onChange={options.onChange}
            />
        </React.Fragment>
    ),
    CurrentPageReport: (options: any) => (
        <span
            style={{
                color: 'var(--text-color)',
                userSelect: 'none',
                width: '120px',
                textAlign: 'center'
            }}
        >
            {options.first} - {options.last} de {options.totalRecords}
        </span>
    )
};

const GenericPaginator: React.FC<GenericPaginatorProps> = ({
    first,
    rows,
    totalRecords,
    onPageChange,
    className = 'justify-content-end'
}) => {
    return <Paginator
            template={paginatorTemplate}
            first={first}
            rows={rows}
            totalRecords={totalRecords}
            onPageChange={onPageChange}
            className={className}
        />;
};

export default GenericPaginator;