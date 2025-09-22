import React from 'react';
import { DataTable, DataTableSortEvent, SortOrder } from 'primereact/datatable';
import { Column } from 'primereact/column';
import { PaginatorPageChangeEvent } from 'primereact/paginator';

interface DynamicColumn<T> {
    field: keyof T | string;
    header: string;
    sortable?: boolean;
    body?: (rowData: T) => React.ReactNode;
    headerStyle?: React.CSSProperties;
    style?: React.CSSProperties;
}

interface DynamicDataTableProps<T> {
    data: T[];
    columns: DynamicColumn<T>[];
    loading?: boolean;
    onEdit?: (rowData: T) => void;
    onDelete?: (rowData: T) => void;
    onRestriction?: (rowData: T) => void;
    showActions?: boolean;
    // Paginación
    totalRecords?: number;
    rows?: number;
    first?: number;
    onPage?: (event: PaginatorPageChangeEvent) => void;

    // Ordenamiento
    sortField?: string;
    sortOrder?: SortOrder;
    onSortChange?: (sortField: string, sortOrder: number) => void;
}

const DynamicDataTable = <T extends { id?: number | string }>({
    data,
    columns,
    loading = false,
    onEdit,
    onDelete,
    onRestriction,
    showActions = true,
    totalRecords = 0,
    rows = 10,
    first = 0,
    onPage,
    sortField,
    sortOrder,
    onSortChange
}: DynamicDataTableProps<T>) => {

    const actionBodyTemplate = (rowData: T) => (
        <div className="flex gap-2 justify-content-center">
            {onRestriction && (
                <span className="cursor-pointer" onClick={() => onRestriction(rowData)}>
                    <i className="pi pi-ban text-red-500"></i>
                </span>
            )}
            {onEdit && (
                <span className="cursor-pointer" onClick={() => onEdit(rowData)}>
                    <i className="pi pi-pencil text-black-500"></i>
                </span>
            )}
            {onDelete && (
                <span className="cursor-pointer" onClick={() => onDelete(rowData)}>
                    <i className="pi pi-trash text-primary-500"></i>
                </span>
            )}
        </div>
    );

    const onSortHandler = (e: DataTableSortEvent) => {
        if (onSortChange) {
            onSortChange(e.sortField as string, e.sortOrder as number);
        }
    };

    return <DataTable
                value={data}
                dataKey="id"
                lazy
                onSort={onSortHandler}
                sortField={sortField}
                sortOrder={sortOrder}
                loading={loading}
                className="datatable-responsive"
                emptyMessage="No se encontraron registros."
            >
                {columns.map((col, index) => (
                    <Column
                        key={index}
                        field={col.field as string}
                        header={col.header}
                        body={col.body}
                        sortable={col.sortable}
                        headerStyle={col.headerStyle}
                        style={col.style}
                    />
                ))}

                {showActions && (
                    <Column
                        header=""
                        body={actionBodyTemplate}
                        style={{ textAlign: 'center', minWidth: '10rem' }}
                    />
                )}
            </DataTable> ;
};

export default DynamicDataTable;