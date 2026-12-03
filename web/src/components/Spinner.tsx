import './Spinner.css'
export default function Spinner({label='Cargando...'}:{label?:string}) {
   return(
        <div className="spinner" role="status">
            <div className="spinner__circle"></div>
            <p className="spinner__label">{label}</p>
        </div>
   )
}